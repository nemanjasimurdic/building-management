using System.IO;
using BuildingManagement.Applications.UtilityInterfaces;

namespace BuildingManagement.Applications.Utilities;

public class Serializer<T> where T : ISerializable, new()
{
    private const char Delimiter = '|';

    public void ToCSV(string fileName, List<T> objects)
    {
        using StreamWriter writer = new StreamWriter(fileName);
        foreach (T obj in objects)
        {
            writer.WriteLine(string.Join(Delimiter, obj.ToCSV()));
        }
    }

    public List<T> FromCSV(string fileName)
    {
        List<T> objects = new List<T>();
        foreach (string line in File.ReadLines(fileName))
        {
            T obj = new T();
            obj.FromCSV(line.Split(Delimiter));
            objects.Add(obj);
        }
        return objects;
    }
}
