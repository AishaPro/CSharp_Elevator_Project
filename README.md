## CSharp_Elevator_Project
Contained in this repository is a comprehensive desktop application simulation of an Elevator system developed in C#. It implements a multi-elevator control system featuring an interactive user interface, smooth animation, timely delegation and dispatch of elevators and a robust data management system.

## Technical Implementation
- **Frontend**: Windows Forms (.NET Framework) with formatted UI components
- **Backend**: C# with object-oriented structure and programming
- **Database**: MS Access with OLEDB driver for persistent data storage
- **Animation**: Smooth elevator movements using timers

## Key Features
# 🏢 Multi-Elevator System

- Two independent elevators operating simultaneously
- Closest-elevator selection algorithm

# 🎮 Interactive User Interface

- External floor request buttons with directional indicators
- Dual Labels with real-time floor displays
- Comprehensive history logging
- Custom triangular and circular button designs

# 📊 Data Management

- MS Access database integration
- Background data processing using BackgroundWorker
- Historical history review system

## Project Structure

ElevatorProject/
├── Form1.cs              # Main application form and UI logic
├── ElevatorDB.accdb      # MS Access database file
└── Properties/           # Application configuration

## Getting Started
#Prerequisites
- .NET Framework 4.7.2 or later
- Microsoft Access Database Engine
- Visual Studio 2022 or compatible IDE

## Installation

- Clone the repository
- Open the solution file in Visual Studio
- Ensure ElevatorDB.accdb is in the output directory
- Build and run the application

## Usage

- Calls: Use triangular buttons to request elevators to floors. It automatically detects which floors its called from
- History Review: Click the log button to view operation history
- Real-time Monitoring: Watch elevator movements and status updates