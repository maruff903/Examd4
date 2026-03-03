namespace task1;

public class Stack<T>
{
    private List<T> _list = new List<T>();

    public void Push(T item)
    {
        _list.Add(item);
    }
    public T Pop()
    {
        if (_list.Count == 0)
        {
            Console.WriteLine("Not  ");
        }

        T lastItem = _list.Last();
        _list.RemoveAt(_list.Count - 1);
        return lastItem;
    }
    public T Peek()
    {
        if (_list.Count == 0)
        {
            Console.WriteLine("Not  ");
        }

        return _list.Last();
    }
    public void Display()
    {
        foreach (var item in _list)
        {
            Console.WriteLine(item);
        }
    }
}
