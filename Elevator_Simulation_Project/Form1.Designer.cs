using System.Diagnostics;

namespace ElevatorProject
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lstBoxElevator = new ListBox();
            btnF3_ToF2 = new Button();
            btnF3_ToF1 = new Button();
            btnF2_ToF3 = new Button();
            btnF2_ToF1 = new Button();
            btnF1_ToF3 = new Button();
            btnF1_ToF2 = new Button();
            openDoor1Floor3 = new PictureBox();
            leftDoor1Floor3 = new PictureBox();
            rightDoor1Floor3 = new PictureBox();
            openDoor2Floor3 = new PictureBox();
            leftDoor2Floor3 = new PictureBox();
            rightDoor2Floor3 = new PictureBox();
            openDoor1Floor2 = new PictureBox();
            openDoor2Floor2 = new PictureBox();
            openDoor1Floor1 = new PictureBox();
            openDoor2Floor1 = new PictureBox();
            leftDoor1Floor2 = new PictureBox();
            leftDoor2Floor2 = new PictureBox();
            leftDoor1Floor1 = new PictureBox();
            leftDoor2Floor1 = new PictureBox();
            rightDoor1Floor2 = new PictureBox();
            rightDoor2Floor1 = new PictureBox();
            rightDoor1Floor1 = new PictureBox();
            rightDoor2Floor2 = new PictureBox();
            movingDoor1Right = new PictureBox();
            movingDoor1Left = new PictureBox();
            movingDoor2Right = new PictureBox();
            movingDoor2Left = new PictureBox();
            panel1 = new Panel();
            btnClearHistory = new Button();
            btnLogHistory = new Button();
            lblElevatorBFloor = new Label();
            lblElevatorAFloor = new Label();
            grBox1 = new GroupBox();
            lblLeft = new Label();
            grBox2 = new GroupBox();
            lblRight = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)openDoor1Floor3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor1Floor3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor1Floor3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)openDoor2Floor3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor2Floor3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor2Floor3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)openDoor1Floor2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)openDoor2Floor2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)openDoor1Floor1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)openDoor2Floor1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor1Floor2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor2Floor2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor1Floor1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor2Floor1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor1Floor2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor2Floor1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor1Floor1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor2Floor2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)movingDoor1Right).BeginInit();
            ((System.ComponentModel.ISupportInitialize)movingDoor1Left).BeginInit();
            ((System.ComponentModel.ISupportInitialize)movingDoor2Right).BeginInit();
            ((System.ComponentModel.ISupportInitialize)movingDoor2Left).BeginInit();
            panel1.SuspendLayout();
            grBox1.SuspendLayout();
            grBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lstBoxElevator
            // 
            lstBoxElevator.FormattingEnabled = true;
            lstBoxElevator.Location = new Point(723, 16);
            lstBoxElevator.Name = "lstBoxElevator";
            lstBoxElevator.Size = new Size(769, 664);
            lstBoxElevator.TabIndex = 1;
            // 
            // btnF3_ToF2
            // 
            btnF3_ToF2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnF3_ToF2.BackColor = Color.Gray;
            btnF3_ToF2.FlatAppearance.BorderSize = 0;
            btnF3_ToF2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnF3_ToF2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnF3_ToF2.FlatStyle = FlatStyle.Popup;
            btnF3_ToF2.Font = new Font("Chewy", 10.2F);
            btnF3_ToF2.ForeColor = Color.White;
            btnF3_ToF2.Location = new Point(308, 82);
            btnF3_ToF2.Name = "btnF3_ToF2";
            btnF3_ToF2.Size = new Size(43, 33);
            btnF3_ToF2.TabIndex = 4;
            btnF3_ToF2.TabStop = false;
            btnF3_ToF2.Text = "2";
            btnF3_ToF2.TextAlign = ContentAlignment.TopCenter;
            btnF3_ToF2.UseVisualStyleBackColor = false;
            btnF3_ToF2.Click += BtnF3_To_F2;
            // 
            // btnF3_ToF1
            // 
            btnF3_ToF1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnF3_ToF1.BackColor = Color.Gray;
            btnF3_ToF1.FlatAppearance.BorderSize = 0;
            btnF3_ToF1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnF3_ToF1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnF3_ToF1.FlatStyle = FlatStyle.Popup;
            btnF3_ToF1.Font = new Font("Chewy", 10.2F);
            btnF3_ToF1.ForeColor = Color.White;
            btnF3_ToF1.Location = new Point(308, 117);
            btnF3_ToF1.Name = "btnF3_ToF1";
            btnF3_ToF1.Size = new Size(43, 33);
            btnF3_ToF1.TabIndex = 5;
            btnF3_ToF1.TabStop = false;
            btnF3_ToF1.Text = "1";
            btnF3_ToF1.TextAlign = ContentAlignment.TopCenter;
            btnF3_ToF1.UseVisualStyleBackColor = false;
            btnF3_ToF1.Click += BtnF3_To_F1;
            // 
            // btnF2_ToF3
            // 
            btnF2_ToF3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnF2_ToF3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnF2_ToF3.BackColor = Color.Gray;
            btnF2_ToF3.FlatAppearance.BorderSize = 0;
            btnF2_ToF3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnF2_ToF3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnF2_ToF3.FlatStyle = FlatStyle.Popup;
            btnF2_ToF3.Font = new Font("Chewy", 10.2F);
            btnF2_ToF3.ForeColor = Color.White;
            btnF2_ToF3.Location = new Point(308, 294);
            btnF2_ToF3.Name = "btnF2_ToF3";
            btnF2_ToF3.Size = new Size(43, 33);
            btnF2_ToF3.TabIndex = 6;
            btnF2_ToF3.TabStop = false;
            btnF2_ToF3.Text = "3";
            btnF2_ToF3.TextAlign = ContentAlignment.BottomCenter;
            btnF2_ToF3.UseVisualStyleBackColor = false;
            btnF2_ToF3.Click += BtnF2_To_F3;
            // 
            // btnF2_ToF1
            // 
            btnF2_ToF1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnF2_ToF1.BackColor = Color.Gray;
            btnF2_ToF1.FlatAppearance.BorderSize = 0;
            btnF2_ToF1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnF2_ToF1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnF2_ToF1.FlatStyle = FlatStyle.Popup;
            btnF2_ToF1.Font = new Font("Chewy", 10.2F);
            btnF2_ToF1.ForeColor = Color.White;
            btnF2_ToF1.Location = new Point(308, 329);
            btnF2_ToF1.Name = "btnF2_ToF1";
            btnF2_ToF1.Size = new Size(43, 33);
            btnF2_ToF1.TabIndex = 7;
            btnF2_ToF1.TabStop = false;
            btnF2_ToF1.Text = "1";
            btnF2_ToF1.TextAlign = ContentAlignment.TopCenter;
            btnF2_ToF1.UseVisualStyleBackColor = false;
            btnF2_ToF1.Click += BtnF2_To_F1;
            // 
            // btnF1_ToF3
            // 
            btnF1_ToF3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnF1_ToF3.BackColor = Color.Gray;
            btnF1_ToF3.FlatAppearance.BorderSize = 0;
            btnF1_ToF3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnF1_ToF3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnF1_ToF3.FlatStyle = FlatStyle.Popup;
            btnF1_ToF3.Font = new Font("Chewy", 10.2F);
            btnF1_ToF3.ForeColor = Color.White;
            btnF1_ToF3.Location = new Point(308, 522);
            btnF1_ToF3.Name = "btnF1_ToF3";
            btnF1_ToF3.Size = new Size(43, 33);
            btnF1_ToF3.TabIndex = 8;
            btnF1_ToF3.TabStop = false;
            btnF1_ToF3.Text = "3";
            btnF1_ToF3.TextAlign = ContentAlignment.BottomCenter;
            btnF1_ToF3.UseVisualStyleBackColor = false;
            btnF1_ToF3.Click += BtnF1_To_F3;
            // 
            // btnF1_ToF2
            // 
            btnF1_ToF2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnF1_ToF2.BackColor = Color.Gray;
            btnF1_ToF2.FlatAppearance.BorderSize = 0;
            btnF1_ToF2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnF1_ToF2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnF1_ToF2.FlatStyle = FlatStyle.Popup;
            btnF1_ToF2.Font = new Font("Chewy", 10.2F);
            btnF1_ToF2.ForeColor = Color.White;
            btnF1_ToF2.Location = new Point(308, 557);
            btnF1_ToF2.Name = "btnF1_ToF2";
            btnF1_ToF2.Size = new Size(43, 33);
            btnF1_ToF2.TabIndex = 9;
            btnF1_ToF2.TabStop = false;
            btnF1_ToF2.Text = "2";
            btnF1_ToF2.TextAlign = ContentAlignment.BottomCenter;
            btnF1_ToF2.UseVisualStyleBackColor = false;
            btnF1_ToF2.Click += BtnF1_To_F2;
            // 
            // openDoor1Floor3
            // 
            openDoor1Floor3.Image = (Image)resources.GetObject("openDoor1Floor3.Image");
            openDoor1Floor3.Location = new Point(131, 58);
            openDoor1Floor3.Name = "openDoor1Floor3";
            openDoor1Floor3.Size = new Size(102, 126);
            openDoor1Floor3.SizeMode = PictureBoxSizeMode.StretchImage;
            openDoor1Floor3.TabIndex = 16;
            openDoor1Floor3.TabStop = false;
            // 
            // leftDoor1Floor3
            // 
            leftDoor1Floor3.Image = (Image)resources.GetObject("leftDoor1Floor3.Image");
            leftDoor1Floor3.Location = new Point(146, 73);
            leftDoor1Floor3.Name = "leftDoor1Floor3";
            leftDoor1Floor3.Size = new Size(36, 111);
            leftDoor1Floor3.SizeMode = PictureBoxSizeMode.StretchImage;
            leftDoor1Floor3.TabIndex = 17;
            leftDoor1Floor3.TabStop = false;
            // 
            // rightDoor1Floor3
            // 
            rightDoor1Floor3.Image = (Image)resources.GetObject("rightDoor1Floor3.Image");
            rightDoor1Floor3.Location = new Point(182, 73);
            rightDoor1Floor3.Name = "rightDoor1Floor3";
            rightDoor1Floor3.Size = new Size(36, 111);
            rightDoor1Floor3.SizeMode = PictureBoxSizeMode.StretchImage;
            rightDoor1Floor3.TabIndex = 18;
            rightDoor1Floor3.TabStop = false;
            // 
            // openDoor2Floor3
            // 
            openDoor2Floor3.Image = (Image)resources.GetObject("openDoor2Floor3.Image");
            openDoor2Floor3.Location = new Point(444, 58);
            openDoor2Floor3.Name = "openDoor2Floor3";
            openDoor2Floor3.Size = new Size(102, 126);
            openDoor2Floor3.SizeMode = PictureBoxSizeMode.StretchImage;
            openDoor2Floor3.TabIndex = 19;
            openDoor2Floor3.TabStop = false;
            // 
            // leftDoor2Floor3
            // 
            leftDoor2Floor3.Image = (Image)resources.GetObject("leftDoor2Floor3.Image");
            leftDoor2Floor3.Location = new Point(459, 73);
            leftDoor2Floor3.Name = "leftDoor2Floor3";
            leftDoor2Floor3.Size = new Size(36, 111);
            leftDoor2Floor3.SizeMode = PictureBoxSizeMode.StretchImage;
            leftDoor2Floor3.TabIndex = 20;
            leftDoor2Floor3.TabStop = false;
            // 
            // rightDoor2Floor3
            // 
            rightDoor2Floor3.Image = (Image)resources.GetObject("rightDoor2Floor3.Image");
            rightDoor2Floor3.Location = new Point(495, 73);
            rightDoor2Floor3.Name = "rightDoor2Floor3";
            rightDoor2Floor3.Size = new Size(36, 111);
            rightDoor2Floor3.SizeMode = PictureBoxSizeMode.StretchImage;
            rightDoor2Floor3.TabIndex = 21;
            rightDoor2Floor3.TabStop = false;
            // 
            // openDoor1Floor2
            // 
            openDoor1Floor2.Image = (Image)resources.GetObject("openDoor1Floor2.Image");
            openDoor1Floor2.Location = new Point(131, 268);
            openDoor1Floor2.Name = "openDoor1Floor2";
            openDoor1Floor2.Size = new Size(102, 126);
            openDoor1Floor2.SizeMode = PictureBoxSizeMode.StretchImage;
            openDoor1Floor2.TabIndex = 22;
            openDoor1Floor2.TabStop = false;
            // 
            // openDoor2Floor2
            // 
            openDoor2Floor2.Image = (Image)resources.GetObject("openDoor2Floor2.Image");
            openDoor2Floor2.Location = new Point(444, 268);
            openDoor2Floor2.Name = "openDoor2Floor2";
            openDoor2Floor2.Size = new Size(102, 126);
            openDoor2Floor2.SizeMode = PictureBoxSizeMode.StretchImage;
            openDoor2Floor2.TabIndex = 23;
            openDoor2Floor2.TabStop = false;
            // 
            // openDoor1Floor1
            // 
            openDoor1Floor1.Image = (Image)resources.GetObject("openDoor1Floor1.Image");
            openDoor1Floor1.Location = new Point(131, 478);
            openDoor1Floor1.Name = "openDoor1Floor1";
            openDoor1Floor1.Size = new Size(102, 126);
            openDoor1Floor1.SizeMode = PictureBoxSizeMode.StretchImage;
            openDoor1Floor1.TabIndex = 24;
            openDoor1Floor1.TabStop = false;
            // 
            // openDoor2Floor1
            // 
            openDoor2Floor1.Image = (Image)resources.GetObject("openDoor2Floor1.Image");
            openDoor2Floor1.Location = new Point(444, 478);
            openDoor2Floor1.Name = "openDoor2Floor1";
            openDoor2Floor1.Size = new Size(102, 126);
            openDoor2Floor1.SizeMode = PictureBoxSizeMode.StretchImage;
            openDoor2Floor1.TabIndex = 25;
            openDoor2Floor1.TabStop = false;
            // 
            // leftDoor1Floor2
            // 
            leftDoor1Floor2.Image = (Image)resources.GetObject("leftDoor1Floor2.Image");
            leftDoor1Floor2.Location = new Point(146, 283);
            leftDoor1Floor2.Name = "leftDoor1Floor2";
            leftDoor1Floor2.Size = new Size(36, 111);
            leftDoor1Floor2.SizeMode = PictureBoxSizeMode.StretchImage;
            leftDoor1Floor2.TabIndex = 26;
            leftDoor1Floor2.TabStop = false;
            // 
            // leftDoor2Floor2
            // 
            leftDoor2Floor2.Image = (Image)resources.GetObject("leftDoor2Floor2.Image");
            leftDoor2Floor2.Location = new Point(459, 283);
            leftDoor2Floor2.Name = "leftDoor2Floor2";
            leftDoor2Floor2.Size = new Size(36, 111);
            leftDoor2Floor2.SizeMode = PictureBoxSizeMode.StretchImage;
            leftDoor2Floor2.TabIndex = 27;
            leftDoor2Floor2.TabStop = false;
            // 
            // leftDoor1Floor1
            // 
            leftDoor1Floor1.Image = (Image)resources.GetObject("leftDoor1Floor1.Image");
            leftDoor1Floor1.Location = new Point(146, 493);
            leftDoor1Floor1.Name = "leftDoor1Floor1";
            leftDoor1Floor1.Size = new Size(36, 111);
            leftDoor1Floor1.SizeMode = PictureBoxSizeMode.StretchImage;
            leftDoor1Floor1.TabIndex = 28;
            leftDoor1Floor1.TabStop = false;
            // 
            // leftDoor2Floor1
            // 
            leftDoor2Floor1.Image = (Image)resources.GetObject("leftDoor2Floor1.Image");
            leftDoor2Floor1.Location = new Point(459, 493);
            leftDoor2Floor1.Name = "leftDoor2Floor1";
            leftDoor2Floor1.Size = new Size(36, 111);
            leftDoor2Floor1.SizeMode = PictureBoxSizeMode.StretchImage;
            leftDoor2Floor1.TabIndex = 29;
            leftDoor2Floor1.TabStop = false;
            // 
            // rightDoor1Floor2
            // 
            rightDoor1Floor2.Image = (Image)resources.GetObject("rightDoor1Floor2.Image");
            rightDoor1Floor2.Location = new Point(182, 283);
            rightDoor1Floor2.Name = "rightDoor1Floor2";
            rightDoor1Floor2.Size = new Size(36, 111);
            rightDoor1Floor2.SizeMode = PictureBoxSizeMode.StretchImage;
            rightDoor1Floor2.TabIndex = 30;
            rightDoor1Floor2.TabStop = false;
            // 
            // rightDoor2Floor1
            // 
            rightDoor2Floor1.Image = (Image)resources.GetObject("rightDoor2Floor1.Image");
            rightDoor2Floor1.Location = new Point(495, 493);
            rightDoor2Floor1.Name = "rightDoor2Floor1";
            rightDoor2Floor1.Size = new Size(36, 111);
            rightDoor2Floor1.SizeMode = PictureBoxSizeMode.StretchImage;
            rightDoor2Floor1.TabIndex = 31;
            rightDoor2Floor1.TabStop = false;
            // 
            // rightDoor1Floor1
            // 
            rightDoor1Floor1.Image = (Image)resources.GetObject("rightDoor1Floor1.Image");
            rightDoor1Floor1.Location = new Point(182, 493);
            rightDoor1Floor1.Name = "rightDoor1Floor1";
            rightDoor1Floor1.Size = new Size(36, 111);
            rightDoor1Floor1.SizeMode = PictureBoxSizeMode.StretchImage;
            rightDoor1Floor1.TabIndex = 32;
            rightDoor1Floor1.TabStop = false;
            // 
            // rightDoor2Floor2
            // 
            rightDoor2Floor2.Image = (Image)resources.GetObject("rightDoor2Floor2.Image");
            rightDoor2Floor2.Location = new Point(495, 283);
            rightDoor2Floor2.Name = "rightDoor2Floor2";
            rightDoor2Floor2.Size = new Size(36, 111);
            rightDoor2Floor2.SizeMode = PictureBoxSizeMode.StretchImage;
            rightDoor2Floor2.TabIndex = 33;
            rightDoor2Floor2.TabStop = false;
            // 
            // movingDoor1Right
            // 
            movingDoor1Right.Image = (Image)resources.GetObject("movingDoor1Right.Image");
            movingDoor1Right.Location = new Point(182, 493);
            movingDoor1Right.Name = "movingDoor1Right";
            movingDoor1Right.Size = new Size(36, 111);
            movingDoor1Right.SizeMode = PictureBoxSizeMode.StretchImage;
            movingDoor1Right.TabIndex = 34;
            movingDoor1Right.TabStop = false;
            // 
            // movingDoor1Left
            // 
            movingDoor1Left.Image = (Image)resources.GetObject("movingDoor1Left.Image");
            movingDoor1Left.Location = new Point(146, 493);
            movingDoor1Left.Name = "movingDoor1Left";
            movingDoor1Left.Size = new Size(36, 111);
            movingDoor1Left.SizeMode = PictureBoxSizeMode.StretchImage;
            movingDoor1Left.TabIndex = 35;
            movingDoor1Left.TabStop = false;
            // 
            // movingDoor2Right
            // 
            movingDoor2Right.Image = (Image)resources.GetObject("movingDoor2Right.Image");
            movingDoor2Right.Location = new Point(495, 493);
            movingDoor2Right.Name = "movingDoor2Right";
            movingDoor2Right.Size = new Size(36, 111);
            movingDoor2Right.SizeMode = PictureBoxSizeMode.StretchImage;
            movingDoor2Right.TabIndex = 0;
            movingDoor2Right.TabStop = false;
            // 
            // movingDoor2Left
            // 
            movingDoor2Left.Image = (Image)resources.GetObject("movingDoor2Left.Image");
            movingDoor2Left.Location = new Point(459, 493);
            movingDoor2Left.Name = "movingDoor2Left";
            movingDoor2Left.Size = new Size(36, 111);
            movingDoor2Left.SizeMode = PictureBoxSizeMode.StretchImage;
            movingDoor2Left.TabIndex = 36;
            movingDoor2Left.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(btnClearHistory);
            panel1.Controls.Add(btnLogHistory);
            panel1.Controls.Add(lblElevatorBFloor);
            panel1.Controls.Add(lblElevatorAFloor);
            panel1.Controls.Add(grBox1);
            panel1.Controls.Add(grBox2);
            panel1.Controls.Add(movingDoor2Left);
            panel1.Controls.Add(movingDoor2Right);
            panel1.Controls.Add(movingDoor1Left);
            panel1.Controls.Add(movingDoor1Right);
            panel1.Controls.Add(rightDoor2Floor2);
            panel1.Controls.Add(rightDoor1Floor1);
            panel1.Controls.Add(rightDoor2Floor1);
            panel1.Controls.Add(rightDoor1Floor2);
            panel1.Controls.Add(leftDoor2Floor1);
            panel1.Controls.Add(leftDoor1Floor1);
            panel1.Controls.Add(leftDoor2Floor2);
            panel1.Controls.Add(leftDoor1Floor2);
            panel1.Controls.Add(openDoor2Floor1);
            panel1.Controls.Add(openDoor1Floor1);
            panel1.Controls.Add(openDoor2Floor2);
            panel1.Controls.Add(openDoor1Floor2);
            panel1.Controls.Add(rightDoor2Floor3);
            panel1.Controls.Add(leftDoor2Floor3);
            panel1.Controls.Add(openDoor2Floor3);
            panel1.Controls.Add(rightDoor1Floor3);
            panel1.Controls.Add(leftDoor1Floor3);
            panel1.Controls.Add(openDoor1Floor3);
            panel1.Controls.Add(btnF1_ToF2);
            panel1.Controls.Add(btnF1_ToF3);
            panel1.Controls.Add(btnF2_ToF1);
            panel1.Controls.Add(btnF2_ToF3);
            panel1.Controls.Add(btnF3_ToF1);
            panel1.Controls.Add(btnF3_ToF2);
            panel1.Location = new Point(27, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 663);
            panel1.TabIndex = 0;
            // 
            // btnClearHistory
            // 
            btnClearHistory.BackColor = Color.DimGray;
            btnClearHistory.Font = new Font("Chewy", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClearHistory.ForeColor = Color.White;
            btnClearHistory.Location = new Point(583, 580);
            btnClearHistory.Name = "btnClearHistory";
            btnClearHistory.Size = new Size(94, 29);
            btnClearHistory.TabIndex = 42;
            btnClearHistory.Text = "Clear History";
            btnClearHistory.UseVisualStyleBackColor = false;
            btnClearHistory.Click += btn_Clear_History;
            // 
            // btnLogHistory
            // 
            btnLogHistory.BackColor = Color.DimGray;
            btnLogHistory.Font = new Font("Chewy", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogHistory.ForeColor = Color.White;
            btnLogHistory.Location = new Point(584, 545);
            btnLogHistory.Name = "btnLogHistory";
            btnLogHistory.Size = new Size(94, 29);
            btnLogHistory.TabIndex = 41;
            btnLogHistory.Text = "Log History";
            btnLogHistory.UseVisualStyleBackColor = false;
            btnLogHistory.Click += btn_Elevator_History;
            // 
            // lblElevatorBFloor
            // 
            lblElevatorBFloor.BorderStyle = BorderStyle.FixedSingle;
            lblElevatorBFloor.Font = new Font("Chewy", 9F, FontStyle.Bold);
            lblElevatorBFloor.ForeColor = Color.Red;
            lblElevatorBFloor.Location = new Point(472, 10);
            lblElevatorBFloor.Name = "lblElevatorBFloor";
            lblElevatorBFloor.Size = new Size(40, 40);
            lblElevatorBFloor.TabIndex = 40;
            lblElevatorBFloor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblElevatorAFloor
            // 
            lblElevatorAFloor.BorderStyle = BorderStyle.FixedSingle;
            lblElevatorAFloor.Font = new Font("Chewy", 9F, FontStyle.Bold);
            lblElevatorAFloor.ForeColor = Color.Red;
            lblElevatorAFloor.Location = new Point(161, 10);
            lblElevatorAFloor.Name = "lblElevatorAFloor";
            lblElevatorAFloor.Size = new Size(40, 40);
            lblElevatorAFloor.TabIndex = 39;
            lblElevatorAFloor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grBox1
            // 
            grBox1.Controls.Add(lblLeft);
            grBox1.Location = new Point(13, 260);
            grBox1.Name = "grBox1";
            grBox1.Size = new Size(99, 91);
            grBox1.TabIndex = 38;
            grBox1.TabStop = false;
            // 
            // lblLeft
            // 
            lblLeft.BorderStyle = BorderStyle.FixedSingle;
            lblLeft.ForeColor = Color.Red;
            lblLeft.Location = new Point(6, 23);
            lblLeft.Name = "lblLeft";
            lblLeft.Size = new Size(87, 57);
            lblLeft.TabIndex = 2;
            lblLeft.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grBox2
            // 
            grBox2.Controls.Add(lblRight);
            grBox2.Location = new Point(578, 260);
            grBox2.Name = "grBox2";
            grBox2.Size = new Size(99, 91);
            grBox2.TabIndex = 37;
            grBox2.TabStop = false;
            // 
            // lblRight
            // 
            lblRight.BorderStyle = BorderStyle.FixedSingle;
            lblRight.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRight.ForeColor = Color.Red;
            lblRight.Location = new Point(6, 23);
            lblRight.Name = "lblRight";
            lblRight.Size = new Size(87, 57);
            lblRight.TabIndex = 2;
            lblRight.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += Timer1_Tick;
            // 
            // timer2
            // 
            timer2.Enabled = true;
            timer2.Tick += Timer2_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1504, 687);
            Controls.Add(lstBoxElevator);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Elevator Control System - 2414531";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)openDoor1Floor3).EndInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor1Floor3).EndInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor1Floor3).EndInit();
            ((System.ComponentModel.ISupportInitialize)openDoor2Floor3).EndInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor2Floor3).EndInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor2Floor3).EndInit();
            ((System.ComponentModel.ISupportInitialize)openDoor1Floor2).EndInit();
            ((System.ComponentModel.ISupportInitialize)openDoor2Floor2).EndInit();
            ((System.ComponentModel.ISupportInitialize)openDoor1Floor1).EndInit();
            ((System.ComponentModel.ISupportInitialize)openDoor2Floor1).EndInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor1Floor2).EndInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor2Floor2).EndInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor1Floor1).EndInit();
            ((System.ComponentModel.ISupportInitialize)leftDoor2Floor1).EndInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor1Floor2).EndInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor2Floor1).EndInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor1Floor1).EndInit();
            ((System.ComponentModel.ISupportInitialize)rightDoor2Floor2).EndInit();
            ((System.ComponentModel.ISupportInitialize)movingDoor1Right).EndInit();
            ((System.ComponentModel.ISupportInitialize)movingDoor1Left).EndInit();
            ((System.ComponentModel.ISupportInitialize)movingDoor2Right).EndInit();
            ((System.ComponentModel.ISupportInitialize)movingDoor2Left).EndInit();
            panel1.ResumeLayout(false);
            grBox1.ResumeLayout(false);
            grBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstBoxElevator;
        private Button btnF3_ToF2;
        private Button btnF3_ToF1;
        private Button btnF2_ToF3;
        private Button btnF2_ToF1;
        private Button btnF1_ToF3;
        private Button btnF1_ToF2;
        private PictureBox openDoor1Floor3;
        private PictureBox leftDoor1Floor3;
        private PictureBox rightDoor1Floor3;
        private PictureBox openDoor2Floor3;
        private PictureBox leftDoor2Floor3;
        private PictureBox rightDoor2Floor3;
        private PictureBox openDoor1Floor2;
        private PictureBox openDoor2Floor2;
        private PictureBox openDoor1Floor1;
        private PictureBox openDoor2Floor1;
        private PictureBox leftDoor1Floor2;
        private PictureBox leftDoor2Floor2;
        private PictureBox leftDoor1Floor1;
        private PictureBox leftDoor2Floor1;
        private PictureBox rightDoor1Floor2;
        private PictureBox rightDoor2Floor1;
        private PictureBox rightDoor1Floor1;
        private PictureBox rightDoor2Floor2;
        private PictureBox movingDoor1Right;
        private PictureBox movingDoor1Left;
        private PictureBox movingDoor2Right;
        private PictureBox movingDoor2Left;
        private Panel panel1;
        private GroupBox grBox1;
        private Label lblLeft;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private GroupBox grBox2;
        private Label lblRight;
        private Label lblElevatorBFloor;
        private Label lblElevatorAFloor;
        private Button btnLogHistory;
        private Button btnClearHistory;
    }
}
