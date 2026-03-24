using Newtonsoft.Json;
using System.IO;


namespace oop.lab3
{
    class Program
    {
        static void SaveTojson(Room[] rooms, string fileName)
        {
            string json = JsonConvert.SerializeObject(rooms, Formatting.Indented);
            File.WriteAllText(fileName, json);
            Console.WriteLine("file was created");
        }
        static Room[] LoadFromjson(string fileName)
        {
            if (File.Exists(fileName))
            {
                string json = File.ReadAllText(fileName);
                Room[] loadedRooms = JsonConvert.DeserializeObject<Room[]>(json);
                Console.WriteLine($"data was loaded: {fileName}");
                return loadedRooms;
            }
            else
            {
                Console.WriteLine("\nfile not found");
                return null;
            }

        }
        static void Main(string[] args)
        {
            Room room1 = new Room(101, 25.5);
            Room room2 = new Room(102);
            Room room3 = new Room(103, 12.6);
            Room room4 = new Room(104, 20.6);
            Room room5 = new Room(105, 24.1);
            Room room6 = new Room(106);
            Room room7 = new Room(107);
            Room room8 = new Room(108);
            Room[] allRooms = { room1, room2, room3, room4, room5, room6, room7, room8 };
            foreach (Room r in allRooms)
            {
                Console.WriteLine(r.ToString());
            }
            Room[] roomsToChange = { room1, room3, room5, room7 };

            foreach (Room r in roomsToChange)
            {
                r.ChangeStatus();
            }
            Console.WriteLine("after changes");
            foreach (Room r in allRooms)
            {
                Console.WriteLine(r.ToString());
            }
            Console.WriteLine($"\ntotal num of rooms: {Room.TotalNum()}");
            string filePath = "hotel.json";
            SaveTojson(roomsToChange, filePath);
            Room[] restoredRoom = LoadFromjson(filePath);
            if (restoredRoom != null)
            {
                Console.WriteLine("\nwas read from file:");
                foreach (Room r in restoredRoom)
                {
                    Console.WriteLine(r.ToString());
                }
            }
        }
    }
}