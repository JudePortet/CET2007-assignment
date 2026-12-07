using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
//using static CET2007_assignment.TeachingSession;

using System.IO;
using System.Text.Json;
using Microsoft.SqlServer.Server;
using System.Data.SqlClient;
using System.Xml.Schema;

namespace CET2007_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create the rooms file if it doesnt exist
            /*
            string roomFilePath = "rooms.json";
            if (!File.Exists(filePath))  
            {
                File.WriteAllText(roomFilePath, "[]");
            }
            */



            //small test case
            /*
            Room room1 = new Room("small computer room", 12, new string[] { "PC's", "ipad", "mouse" }, "ComputerLab", 0001);
            try
            {
                RoomFileHandling RFH = new RoomFileHandling();
                RFH.AddRoom(room1);
                RFH.ReadRooms();
                Logger.Write($"Room {room1.roomID} added to rooms.json file.");
            }
            catch (FileNotFoundException)
            {
                Logger.Write($"An error occurred: FileNotFound exception on '{RoomFileHandling.roomsFile}' encountered.");
            }
            catch (Exception ex)
            {
                Logger.Write($"An error occurred: {ex.Message}");

            }
            */

            Factory factory = new Factory();

            RoomFileHandling RFH = new RoomFileHandling(); //creating RFH before is easier than checking if it exists in each case for large number of rooms?


            //user interface code, making the program usable

            Console.Write("[1] to show rooms\n[2]to show room suitability\n[3] to make a booking\n[4] to cancel a booking\n[5] to search rooms\n[6]sort rooms\n[7]view bookings\n[8] to exit program\nEnter choice here:");
            string sUserChoice = Console.ReadLine();
            int iUserChoice = 0;

            while (iUserChoice > 8 || iUserChoice <= 0)
            {
                try
                {
                    iUserChoice = Convert.ToInt32(sUserChoice);
                }
                catch (FormatException ex)
                {
                    Logger.Write($"An error occurred: {ex.Message}");
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
                    sUserChoice = Console.ReadLine();
                }
            }

            //switch case to branch to correct method
            switch (iUserChoice)
            {
                case 1:
                    //show rooms in rooms file
                    RFH.ReadFromFile();
                    break;
                case 2:
                    //show room suitability for a teaching session

                    break;
                case 3:
                    //make a booking and save to bookings file
                    break;
                case 4:
                    //remove booking from bookings file
                    break;
                case 5:
                    //search for a room by id
                    int iRoomIdToSearch = 0;
                    try
                    {
                        Console.Write("Enter room ID to search for: ");
                        iRoomIdToSearch = Convert.ToInt32(Console.ReadLine());

                    }
                    catch (FormatException ex)
                    {
                        Logger.Write($"User entered invalid data type for room ID: {ex.Message}");
                        Console.WriteLine("Invalid input. Please enter a valid integer for room ID.");
                    }
                    RFH.FindRoomById(iRoomIdToSearch); 
                    break;
                case 6:
                    //sort rooms by id
                    RFH.SortRoomsByID();
                    break;
                case 7:
                    //view bookings in bookings file
                    break;
                case 8:
                    Environment.Exit(0); //terminate program
                    break;
                default:
                    Logger.Write($"An error occurred: Invalid input '{iUserChoice}' entered into system.");
                    break;
            }

        }

        //class created for instancing room objects
        public class Room
        {
            public string roomDetails { get; set; }
            public int capacity { get; set; }
            public string[] equipment { get; set; }
            public string roomType { get; set; }
            public int roomID { get; set; }

            public Room(string roomDetails, int capacity, string[] equipment, string roomType, int roomID)
            {
                this.roomDetails = roomDetails;
                this.capacity = capacity;
                this.equipment = equipment;
                this.roomType = roomType;
                this.roomID = roomID;
            }

            

        }

        public class RoomFileHandling : IFileStorage<Room> //class for file handling of rooms, simpler when separated like this i found
        {
            public static string roomsFile = "rooms.json";

            public RoomFileHandling() { }

            public Room FindRoomById(int id)
            {
                //search the file for the room with a matching id
                List<Room> rooms = ReadFromFile();
                foreach (Room room in rooms)
                {
                    if (room.roomID == id)
                    {
                        Console.WriteLine(room.roomID + ' ' + room.roomDetails + ' ' + room.capacity + ' ' + room.equipment + ' ' + room.roomType);
                        return room;
                    }
                }

                return null;
            }


            public List<Room> ReadFromFile()
            {
                //read the rooms from the file and return a list of rooms
                string jsonRooms = File.ReadAllText(roomsFile);
                List<Room> rooms = JsonSerializer.Deserialize<List<Room>>(jsonRooms);

                //display the list of rooms
                Console.WriteLine("Deserialized list of rooms: ");
                foreach (Room room in rooms)
                {
                    Console.WriteLine(room.roomID + ' ' + room.roomDetails + ' ' + room.capacity + ' ' + room.equipment + ' ' + room.roomType);
                }


                return rooms;
            }

            public void SortRoomsByID()
            {
                //perform bubble sort on room list by roomID, then save to file
                List<Room> roomList = ReadFromFile();

                for (int index = 0; index < roomList.Count - 1; index++)
                {
                    for (int i = 0; i < roomList.Count - 1 - index; i++)
                    {
                        if (roomList[i].roomID > roomList[i + 1].roomID)
                        {
                            Room temp = roomList[i];
                            roomList[i] = roomList[i + 1];
                            roomList[i + 1] = temp;
                        }
                    }
                }

            }

            /*
            public void SaveToFile(List<Room> rooms)
            {
                //serialise data, saving each room from the list into the file

                string roomsToSave = JsonSerializer.Serialize(rooms, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("rooms.json", roomsToSave);
            }

            public void AddToFile(Room room)
            {
                //add a new room instance to the file

                List<Room> rooms = ReadFromFile();
                rooms.Add(room);
                SaveToFile(rooms);
            }
            */
        }

        //class created for instancing staff members
        public class Staff
        {
            public int staffID { get; set; }
            public string name { get; set; }
            public string department { get; set; }

            public Staff(int staffID, string name, string department)
            {
                this.staffID = staffID;
                this.name = name;
                this.department = department;
            }

        }

        public class StaffFileHandling //: IStaffFileStorage
        {
            public static string staffFile = "staff.json";

            public StaffFileHandling() { }

            public List<Staff> ReadStaff()
            {
                //read the staff from the file and return a list of staff members

                string jsonStaff = File.ReadAllText(staffFile);
                List<Staff> staffList = JsonSerializer.Deserialize<List<Staff>>(jsonStaff);

                //display the list of staff members/return idk which to do yet

                Console.WriteLine("Deserialized list of Staff members: ");
                foreach (Staff staffMember in staffList)
                {
                    Console.WriteLine(staffMember.staffID + ' ' + staffMember.name + ' ' + staffMember.department);
                }
                return staffList;
            }

            public void SaveStaff(List<Staff> staffList)
            {
                //serialise data, saving each staff member from the list into the file
                string jsonToSave = JsonSerializer.Serialize(staffList, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("staff.json", jsonToSave);
            }

            public Staff FindStaffById(int id)
            {
                //search the file for the staff member with a matching id
                List<Staff> staffList = ReadStaff();
                foreach (Staff staffMember in staffList)
                {
                    if (staffMember.staffID == id)
                    {
                        Console.WriteLine(staffMember.staffID + ' ' + staffMember.name + ' ' + staffMember.department);
                        return staffMember;
                    }
                }
                return null;
            }

            public void AddStaff(Staff staffMember)
            {
                //add a new staff member instance to the file
                List<Staff> staffList = ReadStaff();
                staffList.Add(staffMember);
                SaveStaff(staffList);
            }

            public void SortStaffByID(Staff staffToAdd)
            {
                //perform insertion sort by staffID on staff list when adding one new item 
                List<Staff> staffList = ReadStaff();
                staffList.Add(staffToAdd); //add item first to prevent index out of range error, found issue when debugging
                int pointer = staffList.Count();
                for (int i = pointer - 1; i > 0; i--)
                {
                    if (staffList[i].staffID < staffToAdd.staffID)
                    {
                        staffList[i + 1] = staffList[i];
                        staffList[i] = staffToAdd;
                    }
                    else
                    {
                        staffList[i + 1] = staffToAdd;
                        break;
                    }
                }
                SaveStaff(staffList);
            }

        }

        //class created for instancing bookings of the rooms by a staff member at a set time
        public class Booking
        {
            public Room room { get; set; }
            public Staff staffMember { get; set; }
            public DateTime date { get; set; }
            public DateTime startTime { get; set; }
            public DateTime endTime { get; set; }


            public Booking(Room room, Staff staffMember, DateTime date, DateTime startTime, DateTime endTime)
            {
                this.room = room;
                this.staffMember = staffMember;
                this.date = date;
                this.startTime = startTime;
                this.endTime = endTime;
            }
        }

        //class created for adding a teacher to a teaching session
        public class TeachingSession
        {
            public string module { get; set; }
            public int studentCount { get; set; }
            public string[] equipmentRequired { get; set; }

            public TeachingSession(string module, int studentCount, string[] equipmentRequired)
            {
                this.module = module;
                this.studentCount = studentCount;
                this.equipmentRequired = equipmentRequired;
            }
        }



        //generic interface for file storage, perhaps use it for rooms, staff and bookings
        public interface IFileStorage<T>
        {
            List<T> ReadFromFile();
            //void SaveToFile(List<T> listToSave);
            //void FindBookingById(int id);
            //void AddBooking(Booking booking);
        }
        
        
        public static class Logger
        {
            private static string logFile = "logs.txt";

            public static void Write(string message)
            {
                File.AppendAllText(logFile, DateTime.Now + " : " + message + "\n");
            }
        }


        //object factory for creating instances of the classes e.g. Room, Staff, Booking, TeachingSession
        public class Factory
        {
            public Room CreateRoom(string details, int capacity, string[] equipment, string type, int id)
            {
                return new Room(details, capacity, equipment, type, id);
            }

            public Staff CreateStaff(int staffID, string name, string department)
            {
                return new Staff(staffID, name, department);
            }

            public Booking CreateBooking(Room room, Staff staff, DateTime date, DateTime start, DateTime end)
            {
                return new Booking(room, staff, date, start, end);
            }
        }


        /*
        public class UserInput
        {
            //allows users to input 
            
            public List<object> userInputRoomAttributes()
            {
                Console.Write("Enter room details: ");
                string roomDetails = Console.ReadLine();

                int capacity = 0;
                Console.Write("Enter room capacity: ");
                while (capacity == 0)
                {
                    try
                    {
                        capacity = Convert.ToInt32(Console.ReadLine());
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for room capacity.");
                    }
                }

                Console.Write("Enter room equipment (comma separated): "); //vs code automatically made this csv split
                string equipmentInput = Console.ReadLine();
                string[] equipment = equipmentInput.Split(',');

                Console.Write("Choose room type: ");
                string roomType = Console.ReadLine();

                int roomID = 0;
                Console.Write("Enter room ID: ");
                while (roomID == 0)
                {
                    try
                    {
                        roomID = Convert.ToInt32(Console.ReadLine());
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer for room capacity.");
                    }
                }

                return new List<object> { roomDetails, capacity, equipment, roomType, roomID };

            }
        }
        */



    }
}
