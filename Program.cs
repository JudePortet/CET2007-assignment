using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static CET2007_assignment.TeachingSession;

using System.IO;
using System.Text.Json;
using Microsoft.SqlServer.Server;

namespace CET2007_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create the rooms file if it doesnt exist
            /*
            string filePath = "rooms.json";
            if (!File.Exists(filePath))  
            {
                File.WriteAllText(filePath, "[]");
            }
            */

            //small test case
            Room room1 = new Room("small computer room", 12, new string[] {"PC's","ipad","mouse"}, "ComputerLab", 0001);
            try
            {
                RoomFileHandling RFH = new RoomFileHandling();
                RFH.AddRoom(room1);
                RFH.ReadRooms();
            }
            catch (FileNotFoundException)
            {
                Logger.Write($"FileNotFound exception on '{RoomFileHandling.roomsFile}' encountered.");
            }
            
        }
    }

    //class created for instancing rooms that are available (or not available depending)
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

    public class RoomFileHandling : IRoomFileStorage
        {
        public static string roomsFile = "rooms.json";

        public RoomFileHandling() { }

        public List<Room> ReadRooms()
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

        public void SaveRooms(List<Room> rooms)
        {
            //serialise data, saving each room from the list into the file

            string jsonToSave = JsonSerializer.Serialize(rooms, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("rooms.json", jsonToSave);
        }

        public Room FindRoomById(int id)
        {
            //search the file for the room with a matching id
            List<Room> rooms = ReadRooms();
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

        public void AddRoom(Room room)
        {
            //add a new room instance to the file

            List<Room> rooms = ReadRooms();
            rooms.Add(room);
            string jsonToSave = JsonSerializer.Serialize(rooms, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("rooms.json", jsonToSave);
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


        public interface IRoomFileStorage
        {
            List<Room> ReadRooms();

            void SaveRooms(List<Room> rooms);

            Room FindRoomById(int id);

            void AddRoom(Room room);
        }

        public static class Logger
        {
            private static string logFile = "logs.txt";

            public static void Write(string message)
            {
                File.AppendAllText(logFile, DateTime.Now + " : " + message + "\n");
            }
        }
    }
}
