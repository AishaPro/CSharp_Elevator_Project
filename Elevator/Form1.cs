using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing.Drawing2D;

namespace ElevatorProject
{
    public partial class Form1 : Form
    {
        private DataSet elevatorDataSet = new();
        private OleDbDataAdapter dataAdapter = null!;
        private OleDbCommandBuilder commandBuilder;

        private readonly string dbConnection = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=ElevatorDB.accdb;";

        private BackgroundWorker ElevatorBackgroundWorker = new BackgroundWorker();

        private readonly object _horizontalLock = new();
        private readonly object _verticalLock = new();

        private ElevatorManager elevatorManager = new(); //new instance of ElevatorManager
        Elevator elevatorA, elevatorB; // the two instances of the moving elevators
        public Form1()
        {
            InitializeDatabaseConnection();
            InitializeBackgroundWorker();
            InitializeComponent();
            InitializeElevators(); //calling the method to initialize elevators. Doing that in the constructor so that elevators are ready when the form loads
        }

        private async void Form1_Load(object sender, EventArgs e) //these are the adjustments to the buttons to make them round or triangular 
        {                                               //placing them in form load so that they are adjusted immediately the form loads
            try
            {
                MakeTriangleDown(btnF3_ToF2);
                MakeTriangleDown(btnF3_ToF1);
                MakeTriangleUp(btnF2_ToF3);
                MakeTriangleDown(btnF2_ToF1);
                MakeTriangleUp(btnF1_ToF3);
                MakeTriangleUp(btnF1_ToF2);
                try
                {
                    if (elevatorDataSet != null)
                    {
                        await Task.Run(() => Load_data_from_db_to_ds());
                        MessageBox.Show("Form loaded successfully!");
                        UpdateFloorDisplay();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error loading data in background", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error during form load", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void MakeRound(Button btn)       //round button alteration method
        {
            GraphicsPath grp = new();
            grp.AddEllipse(1, 1, btn.Width - 3, btn.Height - 3);
            btn.Region = new Region(grp);
        }

        private static void MakeTriangleUp(Button btn)     //upfacing triangle button alteration method
        {
            Point[] trianglePoints = {
            new (btn.Width / 2, 0),
            new (0, btn.Height),
            new (btn.Width, btn.Height)
        };

            using GraphicsPath path = new();
            {
                path.AddPolygon(trianglePoints);
                btn.Region = new Region(path);
            }
        }

        private static void MakeTriangleDown(Button btn)       //downfacing triangle button alteration method
        {
            Point[] trianglePoints = [
            new Point(0,0),
            new Point(btn.Width,0),
            new Point(btn.Width/2, btn.Height)
            ];

            using GraphicsPath path = new();
            {
                path.AddPolygon(trianglePoints);
                btn.Region = new Region(path);
            }
        }

        private void InitializeDatabaseConnection()
        {
            try
            {
                if (string.IsNullOrEmpty(dbConnection))
                {
                    MessageBox.Show("dbconnection is null or empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string databaseFile = "ElevatorDB.accdb";
                if (!File.Exists(databaseFile))
                {
                    MessageBox.Show($"Database file '{databaseFile}' not found. Please ensure it exists in the application directory.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                OleDbConnection connection = new OleDbConnection(dbConnection);
                connection.Open();
                string dbCommand = "SELECT * FROM Elevator";
                dataAdapter = new OleDbDataAdapter(dbCommand, connection);
                commandBuilder = new OleDbCommandBuilder(dataAdapter);

                dataAdapter.InsertCommand = commandBuilder.GetInsertCommand();

                elevatorDataSet = new DataSet();
                dataAdapter.Fill(elevatorDataSet, "Elevator");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database connection: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dataAdapter = null;
            }
        }

        private void InitializeBackgroundWorker()
        {
            ElevatorBackgroundWorker.DoWork += (s, e) =>
            {
                var args = (object[])e.Argument;
                string elevatorName = (string)args[0];
                string actionType = (string)args[1];
                int fromFloor = (int)args[2];
                int toFloor = (int)args[3];
                DateTime eventTime = (DateTime)args[4];

                try
                {
                    string dbconnection = dbConnection;

                    using var connection = new OleDbConnection(dbConnection);
                    {
                        connection.Open();

                        using var adapter = new OleDbDataAdapter("SELECT * FROM Elevator", connection);
                        using var builder = new OleDbCommandBuilder(adapter);
                        {
                            var tempDs = new DataSet();
                            adapter.Fill(tempDs, "Elevator");

                            DataRow newRow = tempDs.Tables["Elevator"].NewRow();
                            newRow["ElevatorName"] = elevatorName;
                            newRow["ActionType"] = actionType;
                            newRow["FromFloor"] = fromFloor;
                            newRow["ToFloor"] = toFloor;
                            newRow["EventTime"] = eventTime;
                            tempDs.Tables["Elevator"].Rows.Add(newRow);

                            int recordsAffected = adapter.Update(tempDs, "Elevator");
                            Console.WriteLine($"Saved record. Records affected: {recordsAffected}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //using (var connection = new OleDbConnection(dbConnection))
                //using (var adapter = new OleDbDataAdapter("SELECT * FROM Elevator", connection))
                //{
                //    var builder = new OleDbCommandBuilder(adapter);
                //    var tempDs = new DataSet();
                //    adapter.Fill(tempDs, "Elevator");

                //    DataRow newRow = tempDs.Tables["Elevator"].NewRow();
                //    newRow["ElevatorName"] = elevatorName;
                //    newRow["ActionType"] = actionType;
                //    newRow["FromFloor"] = fromFloor;
                //    newRow["ToFloor"] = toFloor;
                //    newRow["EventTime"] = eventTime;
                //    tempDs.Tables["Elevator"].Rows.Add(newRow);

                //    adapter.Update(tempDs, "Elevator");
                //}
            };

            ElevatorBackgroundWorker.RunWorkerCompleted += (s, e) =>
            {
                // This runs when background work finishes
                if (e.Error != null)
                {
                    Console.WriteLine($"Background save error: {e.Error.Message}");
                }
                else
                {
                    Console.WriteLine("Background save completed");
                }
            };
        }

        public async Task Load_data_from_db_to_ds()
        {
            try
            {
                if (dataAdapter == null)
                {
                    MessageBox.Show("Database adapter is not initialized. Please check database connection.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (elevatorDataSet == null)
                {
                    elevatorDataSet = new DataSet();
                }

                elevatorDataSet.Clear();
                dataAdapter.Fill(elevatorDataSet, "Elevator");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error loading data from database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void btn_Elevator_History(object sender, EventArgs e)
        {
            try
            {
                Load_data_from_db_to_ds().Wait();

                lstBoxElevator.Items.Clear();

                if (elevatorDataSet != null && elevatorDataSet.Tables.Contains("Elevator"))
                {
                    DataTable table = elevatorDataSet.Tables["Elevator"];

                    string header = "Elevator Name \t | Action Type \t\t | From Floor → To Floor \t | Event Time";
                    lstBoxElevator.Items.Add(header);
                    foreach (DataRow row in table.Rows)
                    {
                        string displayText = $"{row["ElevatorName"]} \t\t | {row["ActionType"]} \t\t | Floor {row["FromFloor"]} → {row["ToFloor"]} \t\t | {row["EventTime"]}";
                        lstBoxElevator.Items.Add(displayText);
                    }

                    lstBoxElevator.TopIndex = 0;

                    Console.WriteLine($"Reloaded {table.Rows.Count} records");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reloading records: {ex.Message}", "Reload Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btn_Clear_History(object sender, EventArgs e)
        {
            try
            {
                lstBoxElevator.Items.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing history: {ex.Message}", "Clear Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public void Update_listbox(string elevatorName, string actionType, int fromFloor, int toFloor, DateTime eventTime)
        {
            try
            {
                lstBoxElevator.Invoke(() =>
                { 
                    if (lstBoxElevator.Items.Count == 0)
                    {
                        string header = "Elevator Name \t | Action Type \t\t | From Floor → To Floor \t | Event Time";
                        lstBoxElevator.Items.Add(header);
                    }
                    string displayText = $"{elevatorName} \t \t| {actionType} \t\t| Floor {fromFloor} → {toFloor} \t\t| {eventTime:T}";
                    lstBoxElevator.Items.Add(displayText);
                    lstBoxElevator.TopIndex = lstBoxElevator.Items.Count - 1;
                });

                if (!ElevatorBackgroundWorker.IsBusy)
                {
                    object[] args = { elevatorName, actionType, fromFloor, toFloor, eventTime };
                    ElevatorBackgroundWorker.RunWorkerAsync(args);
                }
                else
                {
                    Console.WriteLine("Background worker busy, skipping save");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error updating listbox", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //The Elevator and ElevatorManager classes to manage elevator states and operations
        //The real work of moving the elevators will be handled in the Form1 methods below
        public class Elevator               //initializing Elevator class with properties and constructor
        {
            public string Name { get; set; }
            public int CurrentFloor { get; set; }
            public bool IsMoving { get; set; }
            public PictureBox MovingDoorLeft { get; set; }
            public PictureBox MovingDoorRight { get; set; }
            public PictureBox Floor1LeftDoor { get; set; }
            public PictureBox Floor1RightDoor { get; set; }
            public PictureBox Floor2LeftDoor { get; set; }
            public PictureBox Floor2RightDoor { get; set; }
            public PictureBox Floor3LeftDoor { get; set; }
            public PictureBox Floor3RightDoor { get; set; }


            public Elevator(string name, int currentFloor,          //elevator constructor defining all necessary parameters
                PictureBox movingDoorLeft, PictureBox movingDoorRight,
                PictureBox Floor1left, PictureBox Floor1right,
                PictureBox Floor2Left, PictureBox Floor2Right,
                PictureBox Floor3Left, PictureBox Floor3Right)
            {
                Name = name;
                CurrentFloor = currentFloor;
                MovingDoorLeft = movingDoorLeft;
                MovingDoorRight = movingDoorRight;
                Floor1LeftDoor = Floor1left;
                Floor1RightDoor = Floor1right;
                Floor2LeftDoor = Floor2Left;
                Floor2RightDoor = Floor2Right;
                Floor3LeftDoor = Floor3Left;
                Floor3RightDoor = Floor3Right;
            }

            public (PictureBox leftDoor, PictureBox RightDoor) GetFloorDoors(int Floor)
            {
                return Floor switch
                {
                    1 => (Floor1LeftDoor, Floor1RightDoor),
                    2 => (Floor2LeftDoor, Floor2RightDoor),
                    3 => (Floor3LeftDoor, Floor3RightDoor),
                    _ => (Floor1LeftDoor, Floor1RightDoor)
                };
            }
        }

        private void InitializeElevators() //creating method to initialize elevators
        {
            elevatorA = new Elevator("A", 1, movingDoor1Left, movingDoor1Right,
                                             leftDoor1Floor1, rightDoor1Floor1,
                                             leftDoor1Floor2, rightDoor1Floor2,
                                             leftDoor1Floor3, rightDoor1Floor3);

            elevatorB = new Elevator("B", 1, movingDoor2Left, movingDoor2Right,
                                             leftDoor2Floor1, rightDoor2Floor1,
                                             leftDoor2Floor2, rightDoor2Floor2,
                                             leftDoor2Floor3, rightDoor2Floor3);

            elevatorManager.AddElevator(elevatorA);
            elevatorManager.AddElevator(elevatorB);
        }





        //_______________________________________________________________________________________________________________________________________________
        //_______________________________________________________________________________________________________________________________________________
        //This point forward handles all the elevator lists, their functionalities and holds them in memory.
        public class ElevatorManager                                 //initializing ElevatorManager class to manage multiple elevators
        {
            private List<Elevator> Elevators = new(); //creating a list to hold multiple elevators (named Elevators)

            public void AddElevator(Elevator elevator)              //method to add elevators to the Elevators list
            {
                Elevators.Add(elevator);
            }

            public Elevator ClosestElevator(int requestedFloor)     //method to find the closest available elevator to the requested floor
            {
                int shortestDistance = int.MaxValue;
                Elevator closestElevator = null;

                foreach (Elevator elevator in Elevators)
                {
                    if (!elevator.IsMoving)
                    {
                        int distance = Math.Abs(elevator.CurrentFloor - requestedFloor);
                        if (distance < shortestDistance)
                        {
                            shortestDistance = distance;
                            closestElevator = elevator;
                        }
                    }
                }
                return closestElevator;
            }
        }

        public void UpdateFloorDisplay()
        {
            if (lblElevatorAFloor != null && elevatorA != null)
            {
                lblElevatorAFloor.Text = $"{elevatorA.CurrentFloor}";
            }

            if (lblElevatorBFloor != null && elevatorB != null)
            {
                lblElevatorBFloor.Text = $"{elevatorB.CurrentFloor}";
            }
        }

        //this method determines where the elevator is being called and goes to the target
        private async Task StartFromFloor(int startFloor, int targetFloor)
        {
            Elevator closestElevator = elevatorManager.ClosestElevator(startFloor);
            if (closestElevator == null)
            {
                lblLeft.Text = "Elevators busy";
                lblRight.Text = "Elevators busy";
                lblLeft.Visible = true;
                lblRight.Visible = true;

                await Task.Delay(2000);

                lblLeft.Visible = false;
                lblRight.Visible = false;
                return;
            }
            closestElevator.IsMoving = true;

            UpdateFloorDisplay();
            int floorsToMove1 = Math.Abs(closestElevator.CurrentFloor - startFloor);
            int moveDistance = floorsToMove1 * 210;

            if (startFloor > closestElevator.CurrentFloor)
            {
                await DoorMoveUp(closestElevator.MovingDoorLeft, closestElevator.MovingDoorRight, moveDistance);
                Update_listbox(closestElevator.Name, "Door Moves Up", closestElevator.CurrentFloor, startFloor, DateTime.Now);
            }
            else if (startFloor < closestElevator.CurrentFloor)
            {
                await DoorMoveDown(closestElevator.MovingDoorLeft, closestElevator.MovingDoorRight, moveDistance);
                Update_listbox(closestElevator.Name, "Door Moves Down", closestElevator.CurrentFloor, startFloor, DateTime.Now);
            }

            closestElevator.CurrentFloor = startFloor;
            UpdateFloorDisplay();
            await OpenAllDoors(closestElevator);
            Update_listbox(closestElevator.Name, "Door opens", closestElevator.CurrentFloor, startFloor, DateTime.Now);
            await Task.Delay(1000);
            await CloseAllDoors(closestElevator);
            Update_listbox(closestElevator.Name, "Door closes", closestElevator.CurrentFloor, startFloor, DateTime.Now);


            if (closestElevator.CurrentFloor != targetFloor)
            {
                int floorsToMove2 = Math.Abs(closestElevator.CurrentFloor - targetFloor);
                int moveDistance2 = floorsToMove2 * 210;

                if (targetFloor > closestElevator.CurrentFloor)
                {
                    await DoorMoveUp(closestElevator.MovingDoorLeft, closestElevator.MovingDoorRight, moveDistance2);
                    Update_listbox(closestElevator.Name, "Door Moves Up", closestElevator.CurrentFloor, targetFloor, DateTime.Now);
                }
                if (targetFloor < closestElevator.CurrentFloor)
                {
                    await DoorMoveDown(closestElevator.MovingDoorLeft, closestElevator.MovingDoorRight, moveDistance2);
                    Update_listbox(closestElevator.Name, "Door Moves Down", closestElevator.CurrentFloor, targetFloor, DateTime.Now);
                }

                closestElevator.CurrentFloor = targetFloor;
                UpdateFloorDisplay();
                await OpenAllDoors(closestElevator);
                Update_listbox(closestElevator.Name, "Door opens", closestElevator.CurrentFloor, targetFloor, DateTime.Now);
                await Task.Delay(1000);
                await CloseAllDoors(closestElevator);
                Update_listbox(closestElevator.Name, "Door closes", closestElevator.CurrentFloor, targetFloor, DateTime.Now);

                closestElevator.IsMoving = false;
            }
        }



        //Buton event handler methods. Activated onclick in the form1.designer.cs
        private async void BtnF1_To_F2(object sender, EventArgs e)
        {
            await StartFromFloor(1, 2);
        }
        private async void BtnF1_To_F3(object sender, EventArgs e)
        {
            await StartFromFloor(1, 3);
        }
        private async void BtnF2_To_F1(object sender, EventArgs e)
        {
            await StartFromFloor(2, 1);
        }
        private async void BtnF2_To_F3(object sender, EventArgs e)
        {
            await StartFromFloor(2, 3);
        }
        private async void BtnF3_To_F1(object sender, EventArgs e)
        {
            await StartFromFloor(3, 1);
        }
        private async void BtnF3_To_F2(object sender, EventArgs e)
        {
            await StartFromFloor(3, 2);
        }




        //_______________________________________________________________________________________________________________________________________________
        //_______________________________________________________________________________________________________________________________________________
        //This point forward contains all of the code that handle the door open and close functionalities.
        async void Timer1_Tick(object sender, EventArgs e)      //This is the timer that opens and closes the doors left and right
        {
            lock (_horizontalLock)
            {
                bool allFinished = true;
                const int stepSize = 10;

                foreach (HorizontalDoorPair pair in DoorPairs.ToList())
                {
                    if (!pair.Finished)
                    {
                        pair.LeftDoor.Left = MoveTowards(pair.LeftDoor.Left, pair.TargetLeft, stepSize);

                        pair.RightDoor.Left = MoveTowards(pair.RightDoor.Left, pair.TargetRight, stepSize);

                        bool leftDone = pair.LeftDoor.Left == pair.TargetLeft;
                        bool rightDone = pair.RightDoor.Left == pair.TargetRight;

                        if (leftDone && rightDone)
                        {
                            pair.Finished = true;
                        }
                        else
                        {
                            allFinished = false;
                        }
                    }
                }

                DoorPairs.RemoveAll(p => p.Finished);

                if (allFinished || DoorPairs.Count == 0)
                {
                    timer1.Stop();
                }
            }
        }

        //Class to to initialize and hold the elevators.
        public class HorizontalDoorPair
        {
            public PictureBox LeftDoor = new();
            public PictureBox RightDoor = new();
            public int TargetLeft;
            public int TargetRight;
            public bool Finished;
        }
        List<HorizontalDoorPair> DoorPairs = new();

        async Task Door_open_timer(PictureBox leftDoor, PictureBox rightDoor, int targetLeft, int targetRight)
        {
            await AnimateDoors(leftDoor, rightDoor, leftDoor.Left - targetLeft, rightDoor.Left + targetRight);
        }

        async Task Door_close(PictureBox left, PictureBox right, int leftDistance, int rightDistance)
        {
            await AnimateDoors(left, right, left.Left + leftDistance, right.Left - rightDistance);
        }

        private async Task OpenAllDoors(Elevator elevator)              //Opens all elevator doors at once.
        {
            var (leftFloorDoor, rightFloorDoor) = elevator.GetFloorDoors(elevator.CurrentFloor);
            await Door_open_timer(leftFloorDoor, rightFloorDoor, 30, 30);
            await Door_open_timer(elevator.MovingDoorLeft, elevator.MovingDoorRight, 30, 30);
        }

        private async Task CloseAllDoors(Elevator elevator)             //Closes all elevator doors at once.
        {
            var (leftFloorDoor, rightFloorDoor) = elevator.GetFloorDoors(elevator.CurrentFloor);
            await Door_close(leftFloorDoor, rightFloorDoor, 30, 30);
            await Door_close(elevator.MovingDoorLeft, elevator.MovingDoorRight, 30, 30);
        }


        //To open and close doors left and right.
        private async Task AnimateDoors(PictureBox leftDoor, PictureBox rightDoor, int targetLeft, int targetRight)
        {
            lock (_horizontalLock)
            {
                if (DoorPairs.Any(p => p.LeftDoor == leftDoor || p.RightDoor == rightDoor))
                {
                    return; // Skip - doors are already moving
                }

                DoorPairs.Add(new HorizontalDoorPair
                {
                    LeftDoor = leftDoor,
                    RightDoor = rightDoor,
                    TargetLeft = targetLeft,
                    TargetRight = targetRight,
                    Finished = false
                });

                timer1.Start();
            }

            while (true)
            {
                await Task.Delay(50);
                lock (_horizontalLock)
                {
                    var myAnimation = DoorPairs.FirstOrDefault(p => p.LeftDoor == leftDoor && p.RightDoor == rightDoor);
                    if (myAnimation == null || myAnimation.Finished)
                        break;
                }
            }
        }

        //determines how far apart the doors should move.
        private static int MoveTowards(int current, int target, int step)
        {
            if (current < target)
                return Math.Min(current + step, target);
            else if (current > target)
                return Math.Max(current - step, target);
            else
                return current;
        }




        //_______________________________________________________________________________________________________________________________________________
        //_______________________________________________________________________________________________________________________________________________
        //This point forward contains all of the code that handle the door moving up and down functionalities.
        async void Timer2_Tick(object sender, EventArgs e)  //This timer controls the moving doors up and down.
        {
            lock (_verticalLock)
            {
                bool allFinished = true;
                int stepSize = 10;

                foreach (VerticalDoorPair pair in DoorPairsUD)
                {
                    if (!pair.Finish)
                    {
                        pair.LeftDoorUD.Top = MovesTowards(pair.LeftDoorUD.Top, pair.TargetLeftUD, stepSize);
                        pair.RightDoorUD.Top = MovesTowards(pair.RightDoorUD.Top, pair.TargetRightUD, stepSize);

                        bool doorLeftDone = pair.LeftDoorUD.Top == pair.TargetLeftUD;
                        bool doorRightDone = pair.RightDoorUD.Top == pair.TargetRightUD;

                        if (doorLeftDone && doorRightDone)
                        {
                            pair.Finish = true;
                        }
                        else
                        {
                            allFinished = false;
                        }
                    }
                }
                DoorPairsUD.RemoveAll(p => p.Finish);

                if (allFinished || DoorPairsUD.Count == 0)
                {
                    timer2.Stop();
                }
            }
        }

        //This class initiates, holds the doors that go up and down.
        public class VerticalDoorPair
        {
            public PictureBox LeftDoorUD = new();
            public PictureBox RightDoorUD = new();
            public int TargetLeftUD;
            public int TargetRightUD;
            public bool Finish;
        }
        List<VerticalDoorPair> DoorPairsUD = new();

        async Task DoorMoveUp(PictureBox LeftDoorUp, PictureBox RightDoorUp, int MoveDistance)
        {
            await AnimateDoorsUD(
                LeftDoorUp,
                RightDoorUp,
                LeftDoorUp.Top - MoveDistance,
                RightDoorUp.Top - MoveDistance
            );
        }

        async Task DoorMoveDown(PictureBox LeftDoorDown, PictureBox RightDoorDown, int MoveDistance)
        {
            await AnimateDoorsUD(
                LeftDoorDown,
                RightDoorDown,
                LeftDoorDown.Top + MoveDistance,
                RightDoorDown.Top + MoveDistance
            );
        }

        //In charge of moving doors up and down
        private async Task AnimateDoorsUD(PictureBox leftDoorUD, PictureBox rightDoorUD, int targetLeftUD, int targetRightUD)
        {
            lock (_verticalLock)
            {
                if (DoorPairsUD.Any(p => p.LeftDoorUD == leftDoorUD || p.RightDoorUD == rightDoorUD))
                {
                    return; // Skip - doors are already moving
                }

                DoorPairsUD.Add(new VerticalDoorPair
                {
                    LeftDoorUD = leftDoorUD,
                    RightDoorUD = rightDoorUD,
                    TargetLeftUD = targetLeftUD,
                    TargetRightUD = targetRightUD,
                    Finish = false
                });

                if (!timer2.Enabled)
                {
                    timer2.Start();
                }
            }

            while (true)
            {
                await Task.Delay(50);
                lock (_verticalLock)
                {
                    var myAnimation = DoorPairsUD.FirstOrDefault(p => p.LeftDoorUD == leftDoorUD && p.RightDoorUD == rightDoorUD);
                    if (myAnimation == null || myAnimation.Finish)
                        break;
                }
            }
        }

        //determines which direction the doors should go.
        private static int MovesTowards(int current, int target, int step)
        {
            if (current < target)
            {
                return Math.Min(current + step, target); // Moving DOWN
            }
            else if (current > target)
            {
                return Math.Max(current - step, target); // Moving UP
            }
            else
            {
                return current;
            }
        }
    }
}
