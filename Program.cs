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
            Factory factory = new Factory();

            RoomFileHandling RFH = new RoomFileHandling(); //creating RFH before is easier than checking if it exists in each case for large number of rooms?

            BookingFileHandling BFH = new BookingFileHandling(); //creating BFH before is easier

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
                    //make a teaching session, create booking and save to bookings file

                    bool studentCountValid = false;
                    bool roomAvailable = false;
                    bool equipmentAvailable = false;

                    //roomToBook, module, sessionDate, sessionStartTime, sessionEndTime, studentCount
                    Room roomToBook = null;
                    string module = null;
                    DateTime sessionDate = DateTime.MinValue; //vs code recommended MinValue instead of null, so if it works it works. lets see
                    DateTime sessionStartTime = DateTime.MinValue;
                    DateTime sessionEndTime = DateTime.MinValue;
                    int studentCount = 0;

                    while (!studentCountValid || !roomAvailable || !equipmentAvailable)
                    {
                        //ask user to input teaching session details
                        Console.Write("Enter session date (DD/MM/YYYY):"); //enter date 
                        string dateInput = Console.ReadLine();
                        while (!DateTime.TryParse(dateInput, out sessionDate)) //verifies date is a valid date, but not the range
                        {
                            Console.WriteLine("Invalid date. Please try again:");
                            dateInput = Console.ReadLine();
                        }

                        Console.Write("Enter session start time (HH:mm):"); //enter start time, different to date but same datatype rn
                        string startTimeInput = Console.ReadLine();
                        while (!DateTime.TryParse(startTimeInput, out sessionStartTime))
                        {
                            Console.WriteLine("Invalid time. Please try again:");
                            startTimeInput = Console.ReadLine();
                        }

                        Console.Write("Enter session end time (HH:mm):");
                        string endTimeInput = Console.ReadLine();
                        while (!DateTime.TryParse(endTimeInput, out sessionEndTime))
                        {
                            Console.WriteLine("Invalid time. Please try again:");
                            endTimeInput = Console.ReadLine();
                        }

                        int roomID = 0;
                        RFH.ReadFromFile(); //display rooms to user so input is simpler to understand
                        while (roomID == 0 || RFH.FindRoomById(roomID) == null)
                        {
                            Console.Write("Enter ID of room to book fro list: "); //user enters room id to search for
                            roomID = int.TryParse(Console.ReadLine(), out roomID) ? roomID : 0;
                        }
                        roomToBook = RFH.FindRoomById(roomID); //search for room by id


                        studentCount = 0;
                        Console.Write("Enter number of students: "); //student count for booking
                        while (studentCount == 0)
                        {
                            studentCount = int.TryParse(Console.ReadLine(), out studentCount) ? studentCount : 0; //verifies input is a valid int
                        }

                        Console.Write("Enter module name: "); // no verification for module name, could be anything
                        module = Console.ReadLine();

                        Console.WriteLine("Enter required equipment (comma-separated):"); //vs code recommended csv for me
                        string equipmentInput = Console.ReadLine();
                        string[] equipmentRequired = equipmentInput.Split(',');


                        TeachingSession sessionToSave = factory.CreateTeachingSession(roomToBook, module, sessionDate, sessionStartTime, sessionEndTime, studentCount, equipmentRequired);  //room, module, date, start, end, studentCount

                        //ensure requirements match
                        if (roomToBook.capacity < studentCount)
                        {
                            Console.WriteLine("Room capacity is less than the number of students. Booking cannot be made.");
                            break;
                        }
                        if (!equipmentRequired.All(equipment => roomToBook.equipment.Contains(equipment.Trim()))) //vs code recommended. if the room does not contai the equipment, then user cannot book. relies on user typing correctly though
                        {
                            Console.WriteLine("Room does not have all the required equipment. Booking cannot be made.");
                            break;
                        }

                        //check that the room is available for the requested time slot
                        List<Booking> existingBookings = BFH.ReadFromFile();
                        if (existingBookings.Any(b => b.room.roomID == roomToBook.roomID && b.date.Date == sessionDate.Date && ((sessionStartTime >= b.startTime && sessionStartTime < b.endTime) || (sessionEndTime > b.startTime && sessionEndTime <= b.endTime))))
                        {
                            Console.WriteLine("Room is already booked for the requested time slot. Booking cannot be made.");
                            break;
                        }
                    }

                    //create the booking and save to bookings file
                    Booking bookingToSave = factory.CreateBooking(roomToBook, module, sessionDate, sessionStartTime, sessionEndTime, studentCount);
                    BFH.AddBooking(bookingToSave);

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
                    //sort rooms by criteria e.g. ID, capacity, equipment, room type
                    Console.WriteLine("Which criteria would you like to sort by? (ID, capacity, room type)");
                    string sortCriteria = Console.ReadLine();
                    switch (sortCriteria.ToLower()) 
                    {
                        case "id":
                            RFH.SortRoomsByID();
                            break;
                        case "capacity":
                            RFH.SortRoomsByCapacity();
                            break;
                        case "room type":
                            RFH.SortRoomsByRoomType();
                            break;
                        default:
                            Console.WriteLine("Invalid criteria. Please try again.");
                            break;
                    }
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

            public override string ToString()
            {
                return $"ID: {roomID}\nDetails: {roomDetails}\n Capacity: {capacity} \nEquipment: {string.Join(", ", equipment)}\nRoom Type: {roomType}";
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
                    room.ToString();
                    Console.WriteLine($"ID: {room.roomID} - {room.roomDetails} Details: Capacity: {room.capacity}, Room Type: {room.roomType}");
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

            public void SortRoomsByCapacity()
            {
                //perform bubble sort on room list by capacity, then save to file
                List<Room> roomList = ReadFromFile();
                for (int index = 0; index < roomList.Count - 1; index++)
                {
                    for (int i = 0; i < roomList.Count - 1 - index; i++)
                    {
                        if (roomList[i].capacity > roomList[i + 1].capacity)
                        {
                            Room temp = roomList[i];
                            roomList[i] = roomList[i + 1];
                            roomList[i + 1] = temp;
                        }
                    }
                }
            }

            public void SortRoomsByRoomType()
            {
                //sort by room type (alphabetically?) then save?
            }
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

        //class created for instancing bookings of the rooms by a staff member at a set time
        public class Booking
        {
            public Room room { get; set; }
            public string module { get; set; }
            public DateTime date { get; set; }
            public DateTime startTime { get; set; }
            public DateTime endTime { get; set; }
            public int studentCount { get; set; }

            private static string bookingRecords = "bookings.json";


            public Booking(Room room, string module, DateTime date, DateTime startTime, DateTime endTime, int studentCount)
            {
                this.room = room;
                this.module = module;
                this.date = date;
                this.startTime = startTime;
                this.endTime = endTime;
                this.studentCount = studentCount;
            }
        }

        //class created for adding a teacher to a teaching session
        public class TeachingSession
        {
            public string module { get; set; }
            public int studentCount { get; set; }
            public string[] equipmentRequired { get; set; }
            public DateTime date { get; set; }
            public DateTime startTime { get; set; }
            public DateTime endTime { get; set; }

            public TeachingSession(string module, DateTime sessionDate, DateTime sessionStartTime, DateTime sessionEndTime, int studentCount, string[] equipmentRequired)
            {
                this.module = module;
                this.date = sessionDate;
                this.startTime = sessionStartTime;
                this.endTime = sessionEndTime;
                this.studentCount = studentCount;
                this.equipmentRequired = equipmentRequired;
            }
        }

        public class BookingFileHandling : IFileStorage<Booking>
        {
            private string bookingRecords = "bookings.json";
            public List<Booking> ReadFromFile()
            {
                string jsonBookings = File.ReadAllText(bookingRecords);
                List<Booking> bookings = JsonSerializer.Deserialize<List<Booking>>(jsonBookings);
                //display the list of bookings
                /*
                Console.WriteLine("Deserialized list of bookings: ");
                foreach (Booking booking in bookings)
                {
                    Console.WriteLine(booking.room.roomID + ' ' + booking.staffMember.staffID + ' ' + booking.date + ' ' + booking.startTime + ' ' + booking.endTime);
                }
                */
                return bookings;
            }
            public void SaveBookings(List<Booking> bookings)
            {
                string jsonToSave = JsonSerializer.Serialize(bookings, new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(bookingRecords, jsonToSave);
            }

            public void AddBooking(Booking booking)
            {
                List<Booking> bookings = ReadFromFile();
                bookings.Add(booking);
                SaveBookings(bookings);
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
            /*
            public Room CreateRoom(string details, int capacity, string[] equipment, string type, int id)
            {
                return new Room(details, capacity, equipment, type, id);
            }

            public Staff CreateStaff(int staffID, string name, string department)
            {
                return new Staff(staffID, name, department);
            }
            */
            public Booking CreateBooking(Room room, string module, DateTime date, DateTime start, DateTime end, int studentCount)
            {
                return new Booking(room, module, date, start, end, studentCount);
            }

            public TeachingSession CreateTeachingSession(Room roomToBook, string module, DateTime sessionDate, DateTime sessionStartTime, DateTime sessionEndTime, int studentCount, string[] equipmentRequired)
            {
                return new TeachingSession(module, sessionDate, sessionStartTime, sessionEndTime, studentCount, equipmentRequired);
            }
        }
    }
}
