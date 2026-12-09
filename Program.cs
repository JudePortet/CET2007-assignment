using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
//using static CET2007_assignment.TeachingSession;

using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Schema;
using static CET2007_assignment.Program;

namespace CET2007_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Factory factory = new Factory(); //creates factory object to create instances of classes, e.g. Booking, TeachingSession

            RoomFileHandling RFH = new RoomFileHandling(); //creating RFH before is easier than checking if it exists in each case for large number of rooms

            BookingFileHandling BFH = new BookingFileHandling(); //creating BFH before is easier

            int iUserChoice = 0;
            do
            {
                //user interface code, making the program usable

                Console.WriteLine("Welcome to the room booking system!\n");
                Console.Write("[1] to show rooms\n[2] to show room suitability\n[3] to make a booking\n[4] to cancel a booking\n[5] to search rooms\n[6] to sort rooms\n[7] to view bookings\n[8] to exit program\n\nEnter choice here:");
                string sUserChoice = Console.ReadLine();
                iUserChoice = 0;
                //Console.Clear();

                while (iUserChoice > 8 || iUserChoice <= 0)
                {
                    try
                    {
                        iUserChoice = Convert.ToInt32(sUserChoice);
                    }
                    catch (FormatException ex)
                    {
                        Logger.Write($"User Input Error: {ex.Message}");
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 8.");
                        sUserChoice = Console.ReadLine();
                    }
                }

                Console.WriteLine("");

                //switch case to branch to correct method
                switch (iUserChoice)
                {
                    case 1:
                        //show rooms in rooms file
                        RFH.ReadFromFile();
                        Logger.Write($"User accessed {RoomFileHandling.roomsFile}");
                        break;

                    case 2:
                        //show room suitability for a teaching session
                        Logger.Write($"Room suitability check by user");
                        break;

                    case 3:
                        //make a teaching session, create booking and save to bookings file

                        bool studentCountValid = false;
                        bool roomAvailable = false;
                        bool equipmentAvailable = false;

                        //roomToBook, module, sessionDate, sessionStartTime, sessionEndTime, studentCount
                        Room roomToBook = null;
                        string module = null;
                        DateTime sessionDate = DateTime.MinValue; //vs code recommended MinValue instead of null for DateTime, so if it works it works. lets see
                        DateTime sessionStartTime = DateTime.MinValue;
                        DateTime sessionEndTime = DateTime.MinValue;
                        int studentCount = 0;
                        TeachingSession sessionToSave = null;

                        while (!studentCountValid || !roomAvailable || !equipmentAvailable)
                        {
                            //ask user to input teaching session details

                            //roomID
                            int roomID = 0;
                            RFH.ReadFromFile(); //display rooms to user so input is simpler to understand
                            while (roomID == 0 || RFH.FindRoomById(roomID) == null)
                            {
                                Console.Write("Enter ID of room to book fro list: "); //user enters room id to search for
                                roomID = int.TryParse(Console.ReadLine(), out roomID) ? roomID : 0;
                            }
                            roomToBook = RFH.FindRoomById(roomID); //search for room by id

                            //date, time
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

                            //check if booking clashes
                            List<Booking> existingBookings = BFH.ReadFromFile();
                            if (existingBookings.Any(b => b.room.roomID == roomToBook.roomID && b.date.Date == sessionDate.Date && ((sessionStartTime >= b.startTime && sessionStartTime < b.endTime) || (sessionEndTime > b.startTime && sessionEndTime <= b.endTime))))
                            {
                                Console.WriteLine("Room is already booked for the requested time slot. Booking cannot be made.");
                                continue;
                            }

                            //student count
                            studentCount = 0;
                            Console.Write("Enter number of students: "); //student count for booking
                            while (studentCount == 0)
                            {
                                studentCount = int.TryParse(Console.ReadLine(), out studentCount) ? studentCount : 0; //verifies input is a valid int
                            }

                            //is capacity enough for students, if not, new room
                            if (roomToBook.capacity < studentCount)
                            {
                                Console.WriteLine("Room capacity is less than the number of students. Booking cannot be made.");
                                continue;
                            }

                            //module name
                            Console.Write("Enter module name: "); // no verification for module name, could be anything
                            module = Console.ReadLine();

                            //equipment required
                            Console.WriteLine("Enter required equipment (comma-separated):"); //vs code recommended csv for me
                            string equipmentInput = Console.ReadLine();
                            string[] equipmentRequired = equipmentInput.Split(',');

                            //checks whether room has all the required equipment, if not, new room
                            if (!equipmentRequired.All(equipment => roomToBook.equipment.Contains(equipment.Trim()))) //vs code recommended. if the room does not contai the equipment, then user cannot book. relies on user typing correctly though
                            {
                                Console.WriteLine("Room does not have all the required equipment. Booking cannot be made. Please retry.");
                                continue;
                            }

                            //only create teaching session if all conditions are met and valid
                            sessionToSave = factory.CreateTeachingSession(roomToBook, module, sessionDate, sessionStartTime, sessionEndTime, studentCount, equipmentRequired);  //room, module, date, start, end, studentCount
                        }

                        //create the booking and save to bookings file
                        Booking bookingToSave = factory.CreateBooking(roomToBook, sessionToSave);
                        BFH.AddBooking(bookingToSave);

                        Logger.Write($"User booked room with ID:{roomToBook.roomID} for {sessionDate.ToString()} between {sessionStartTime.ToString()} and {sessionEndTime.ToString()}.");

                        break;

                    case 4:
                        //remove booking from bookings file (come back to this)

                        BFH.ShowBookings(); //show bookings to user so they can choose which to delete
                        int bookingIdToDelete = 0;

                        while (bookingIdToDelete == 0 || BFH.ReadFromFile().All(b => b.room.roomID != bookingIdToDelete)) //vs code generated condition, matches my intent
                        {
                            Console.Write("Enter the bookingID of the booking to delete: "); //means each booking must have a bookingID
                            if (!int.TryParse(Console.ReadLine(), out bookingIdToDelete))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid integer for bookingID.");
                                continue;
                            }
                            if (BFH.ReadFromFile().All(b => b.room.roomID != bookingIdToDelete))
                            {
                                Console.WriteLine("Booking ID not found. Please enter a valid booking ID.");
                                continue;
                            }
                        }

                        //BFH.RemoveBooking(bookingIdToDelete);

                        Logger.Write($"User deleted booking ID:{bookingIdToDelete}");

                        break;

                    case 5:
                        //search for a room by id
                        int iRoomIdToSearch = 0;
                        while (iRoomIdToSearch == 0)
                        {
                            try
                            {
                                Console.Write("Enter room ID to search for: ");
                                int.TryParse(Console.ReadLine(), out iRoomIdToSearch);

                            }
                            catch (FormatException ex)
                            {
                                Logger.Write($"User input error: {ex.Message}");
                                Console.WriteLine("Invalid input. Please enter a valid integer for room ID.");
                            }
                        }

                        RFH.FindRoomById(iRoomIdToSearch);
                        Logger.Write($"User accessed room with room ID:{iRoomIdToSearch}");
                        break;

                    case 6:
                        //sort rooms by criteria e.g. ID, capacity, equipment, room type
                        Console.WriteLine("Which criteria would you like to sort by? (ID, capacity)");
                        string sortCriteria = Console.ReadLine();
                        switch (sortCriteria.ToLower())
                        {
                            case "id":
                                RFH.SortRoomsByID();
                                Logger.Write("User displayed room list sorted by ID");
                                break;

                            case "capacity":
                                RFH.SortRoomsByCapacity();
                                Logger.Write("User displayed room list sorted by capacity");
                                break;

                            default:
                                Console.WriteLine("Invalid criteria. Please try again.");
                                break;
                        }
                        break;

                    case 7:
                        //view bookings in bookings file
                        BFH.ShowBookings();
                        Logger.Write("User viewed bookings list");
                        break;

                    case 8:
                        Environment.Exit(0); //terminate program
                        break;

                    default:
                        Logger.Write($"An error occurred: Invalid input '{iUserChoice}' entered into system.");
                        break;
                }
                Console.WriteLine("Press a key to continue");
                Console.ReadKey();
                Console.Clear();

            } while(iUserChoice != 8);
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

            public override string ToString() //overridden so displays nicely
            {
                return $"ID: {this.roomID} - {this.roomDetails} Details: Capacity: {this.capacity}, Room Type: {this.roomType}";
            }
        }

        public class RoomFileHandling : IFileStorage<Room> //class for file handling of rooms, simpler when separated like this i found
        {
            public static string roomsFile = "rooms.json";
            private static RoomFileHandling instance;

            public static RoomFileHandling Instance //this acts like the constructor for the singleton pattern, so only one instance of this class can exist at a time. 
            {
                get
                {
                    if (instance == null)
                    {
                        instance = new RoomFileHandling();
                    }
                    return instance;
                }
            }

            public Room FindRoomById(int id)
            {
                //search the file for the room with a matching id
                List<Room> rooms = ReadFromFile();
                foreach (Room room in rooms)
                {
                    if (room.roomID == id)
                    {
                        Console.WriteLine(room.ToString());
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
                    Console.WriteLine(room.ToString());
                }
                return rooms;
            }

            public void SortRoomsByID() //could have polymorphismed but not necessary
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

            public Booking(Room room, TeachingSession sessionToSave)
            {
                this.room = room;
                this.module = sessionToSave.module;
                this.date = sessionToSave.date;
                this.startTime = sessionToSave.startTime;
                this.endTime = sessionToSave.endTime;
                this.studentCount = sessionToSave.studentCount;
            }
        }

        

        public class BookingFileHandling : IFileStorage<Booking>
        {
            private string bookingRecords = "bookings.json";
            private static BookingFileHandling instance; //singleton design pattern also

            public static BookingFileHandling Instance //this acts like the constructor for the singleton pattern, so only one instance of this class can exist at a time. 
            {
                get
                {
                    if (instance == null)
                    {
                        instance = new BookingFileHandling();
                    }
                    return instance;
                }
            }

            public List<Booking> ReadFromFile()
            {
                string jsonBookings = File.ReadAllText(bookingRecords);
                List<Booking> bookings = JsonSerializer.Deserialize<List<Booking>>(jsonBookings);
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

            public void RemoveBooking(Booking booking)
            {
                List<Booking> bookings = ReadFromFile();
                bookings.Remove(booking);
                SaveBookings(bookings);
            }

            public void ShowBookings()
            {
                List<Booking> bookings = ReadFromFile();
                foreach (Booking booking in bookings)
                {
                    Console.WriteLine($"Room ID: {booking.room.roomID}, Module: {booking.module}, Date: {booking.date.ToShortDateString()}, Start Time: {booking.startTime.ToShortTimeString()}, End Time: {booking.endTime.ToShortTimeString()}, Student Count: {booking.studentCount}");
                }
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

        //generic interface for file storage, perhaps use it for rooms, staff and bookings. uses polymorphism.
        public interface IFileStorage<T>
        {
            List<T> ReadFromFile();
        }
        
        public class Logger
        {
            private static string logFile = "logs.txt";
            private static Logger instance;

            public static Logger Instance  //logger is singleton too, 
            {
                get
                {
                    if (instance == null)
                    {
                        instance = new Logger();
                    }
                    return instance;
                }
            }

            public static void Write(string message)
            {
                File.AppendAllText(logFile, DateTime.Now + " : " + message + "\n");
            }
        }


        //object factory for creating instances of the classes e.g. Booking, TeachingSession
        //this is helpful for centralising creation of objects and for maintainability, as changes to object creation can be made in one place
        public class Factory
        {
            public Booking CreateBooking(Room room, TeachingSession sessionToSave)
            {
                return new Booking(room, sessionToSave);
            }

            public TeachingSession CreateTeachingSession(Room roomToBook, string module, DateTime sessionDate, DateTime sessionStartTime, DateTime sessionEndTime, int studentCount, string[] equipmentRequired)
            {
                return new TeachingSession(module, sessionDate, sessionStartTime, sessionEndTime, studentCount, equipmentRequired);
            }
        }
    }
}
