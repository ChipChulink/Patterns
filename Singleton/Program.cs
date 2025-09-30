
public class Program
{
    public static void Main(string[] args)
    {
        Building building = Building.Instance;

        building.Elevator.MoveTo(3);
        building.Elevator.MoveTo(10);
    }
}

public class Elevator
{
    private static Elevator _instance;

    public static Elevator Instance => _instance ??= new Elevator();

    public int CurrentFloor { get; private set; } = 1;

    private Elevator() { }

    public void MoveTo(int floor)
    {
        if (Building.Instance.Floors.ContainsKey(floor))
        {
            Console.WriteLine($"Лифт едет с {CurrentFloor} на {floor}");
            Console.WriteLine($"Комнаты на {floor} этаже: {Building.Instance.Floors[floor].Rooms[0]}, {Building.Instance.Floors[floor].Rooms[1]}" );
            CurrentFloor = floor;
        } else
        {
            Console.WriteLine($"Этажа {floor} не существует");
        }
    }
}

public struct Floor
{
    public int FloorNumber { get; }
    public string[] Rooms { get; } = new string[2];

    public Floor(int floorNumber)
    {
        FloorNumber = floorNumber;
        Rooms = [ "Комната " + (floorNumber * 2 - 1), "Комната " + floorNumber * 2];
    }
}


public class Building
{
    private static Building _instance;

    public static Building Instance => _instance ??= new Building();

    public Dictionary<int, Floor> Floors { get; } = new Dictionary<int, Floor>();
    public Elevator Elevator => Elevator.Instance;

    private Building()
    {
        InitializeFloors();
    }

    private void InitializeFloors()
    {
        for (int i = 1; i < 11; i++)
        {
            Floors.Add(i, new Floor(i));
        }
    }
}
