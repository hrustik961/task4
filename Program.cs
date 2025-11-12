using System.Text;

namespace task_4
{
  public interface IGeographicInfo
  {
    void GetDetailedInfo();
  }

  public abstract class GeographicObject
  {
    public string Name { get; private set; }
    public double X { get; private set; }
    public double Y { get; private set; }
    public string Description { get; set; }

    public GeographicObject(string name, double x, double y, string description = "")
    {
      Name = name;
      X = x;
      Y = y;
      Description = description;
    }

    public virtual void GetInfo()
    {
      Console.WriteLine($"\nОб'єкт: {Name} (загальна інформація)");
      Console.WriteLine($"Координати: ({X}, {Y})");
    }

    public abstract void ShowDetails();
  }

  public class River : GeographicObject, IGeographicInfo
  {
    public double FlowSpeed { get; set; }
    public double Length { get; set; }

    public River(string name, double x, double y, double flowSpeed, double length, string description = "")
         : base(name, x, y, description)
    {
      FlowSpeed = flowSpeed;
      Length = length;
    }

    public override void ShowDetails()
    {
      Console.WriteLine($"\nРІЧКА: {Name} ({Description})");
      Console.WriteLine($"\tКоординати: ({X}, {Y})");
      Console.WriteLine($"\tШвидкість течії: {FlowSpeed} м/с");
      Console.WriteLine($"\tДовжина: {Length} км");
    }

    public void GetDetailedInfo()
    {
      ShowDetails();
    }
  }
  public class Mountain : GeographicObject, IGeographicInfo
  {
    public double HighestPoint { get; set; }

    public Mountain(string name, double x, double y, double highestPoint, string description = "")
         : base(name, x, y, description)
    {
      HighestPoint = highestPoint;
    }

    public override void ShowDetails()
    {
      Console.WriteLine($"\nГОРА: {Name} ({Description})");
      Console.WriteLine($"\tКоординати: ({X}, {Y})");
      Console.WriteLine($"\tНайвища точка: {HighestPoint} м");
    }

    public void GetDetailedInfo()
    {
      ShowDetails();
    }
  }

  class Program
  {
    static void Main(string[] args)
    {
      Console.OutputEncoding = Encoding.UTF8;

      Console.WriteLine("Абстрактні об'єкти та Інтерфейси\n");

      GeographicObject dnipro = new River("Дніпро", 48.46, 35.04, 3.1, 2201, "найдовша річка України");
      GeographicObject hoverla = new Mountain("Говерла", 48.16, 24.50, 2061, "найвища вершина");

      dnipro.ShowDetails();
      hoverla.ShowDetails();

      dnipro.GetInfo();
      hoverla.GetInfo();

      Console.WriteLine("\n\nІнтерфейс IGeographicInfo");

      IGeographicInfo[] infoObjects = new IGeographicInfo[]
      {
                (River)dnipro,
                (Mountain)hoverla,
                new River("Тиса", 46.50, 20.00, 2.5, 966, "найдовша притока Дунаю"),
                new Mountain("Петрос", 48.15, 24.45, 2020, "друга за висотою гора")
      };

      foreach (var obj in infoObjects)
      {
        obj.GetDetailedInfo();
      }

      Console.ReadKey();
    }
  }
}