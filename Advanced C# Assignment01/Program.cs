//Q1-
//A Generic Class is a class that works with different data types using a type parameter T.
//Why use Generics?
//Code reusability.
//Type safety.
//Less code duplication.
//Better performance.

//Q2-

public class Container<T>
{
    private T item;

    public void Add(T value)
    {
        item = value;
    }

    public T Get()
    {
        return item;
    }
}

//Q-3 
//Multiple type parameters mean using more than one generic type in a class.

public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

//Q-4
//A Generic Method is a method that works with different data types.

class Program
{
    static void Main(string[] args)
    {

    }
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
    //Q-5

    public static T FindMax<T>(T a, T b)
    where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }

    //Q-6 A Generic Interface is an interface that uses a type parameter.
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
    }

    //Q-7 The struct constraint means T must be a value type.
    public class Test<T> where T : struct
    {
        public T Value { get; set; }
    }

    //Q-8 The class constraint means T must be a reference type.
    public class Testclass<T> where T : class
    {
        public T Value { get; set; }
    }

    //Q-9 The new() constraint means T must have a public parameterless constructor.
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }

    //Q-10 The Interface Constraint means T must implement a specific interface.
    public interface IPrintable
    {
        void Print();
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }

    //Q-11 The Base Class Constraint means T must inherit from a specific class.
    public class Animal
    {
    }

    public class AnimalContainer<T> where T : Animal
    {
        public T Item { get; set; }
    }

    //Q-12 Multiple Constraints allow applying more than one restriction to T.
    public class Repository<T>
    where T : Animal, IPrintable, new()
    {
        public T Create()
        {
            return new T();
        }
    }

    //Q-13 The default keyword returns the default value of a type.
    //int → 0
    //bool → false
    //Reference types → null
    public static T GetDefault<T>()
    {
        return default(T);
    }

    //Q-14 

    public class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index >= 0 && index < items.Count)
                return items[index];

            return default(T);
        }
    }

    //Q-15 Covariance allows assigning a more derived type to a less derived type using out.
    public interface IProducer<out T>
    {
        T GetItem();
    }
    //Example: IProducer<string> can be assigned to IProducer<object>.

    //Q-16 Contravariance allows using a less derived type where a more derived type is expected using in.
    public interface IConsumer<in T>
    {
        void Consume(T item);
    }
    //Example: IConsumer<object> can be assigned to IConsumer<string>.

    //Q-17(output).
    //Contravariance(in) : Works with method parameters(input).

    //Q-18 Static members in generic classes belong to each constructed type separately.

    






}
//Q-19 You can inherit from a generic class by specifying its type parameter.

public class Repository<T>
{
    public T Item { get; set; }
}

public class BookRepository : Repository<string>
{
}

//Q-20
public class Cache<TKey, TValue> where TKey : notnull
{
    private class CacheItem
    {
        public TValue Value;
        public DateTime Expiration;

        public CacheItem(TValue value, TimeSpan duration)
        {
            Value = value;
            Expiration = DateTime.UtcNow.Add(duration);
        }
    }

    private Dictionary<TKey, CacheItem> items =
        new Dictionary<TKey, CacheItem>();

    // Add
    public void Add(TKey key, TValue value, TimeSpan duration)
    {
        items[key] = new CacheItem(value, duration);
    }

    // Get
    public TValue Get(TKey key)
    {
        if (Contains(key))
            return items[key].Value;

        return default(TValue);
    }

    // Remove
    public bool Remove(TKey key)
    {
        return items.Remove(key);
    }

    // Contains
    public bool Contains(TKey key)
    {
        if (!items.ContainsKey(key))
            return false;

        if (DateTime.UtcNow >= items[key].Expiration)
        {
            items.Remove(key);
            return false;
        }

        return true;
    }
}

// Main Method
public class myProgram
{
    public static void Main()
    {
        Cache<string, string> cache =
            new Cache<string, string>();

        cache.Add("Name", "Ahmed", TimeSpan.FromSeconds(60));

        Console.WriteLine(cache.Get("Name"));

        Console.WriteLine(cache.Contains("Name"));

        cache.Remove("Name");

        Console.WriteLine(cache.Contains("Name"));
    }
}