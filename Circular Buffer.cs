public class CircularBuffer<T>
{
    private T[] buffer;
    private int head;
    private int tail;
    private int count;

    public int Capacity { get; }
    public bool IsFull => count == Capacity;
    public bool IsEmpty => count == 0;

    public CircularBuffer(int capacity)
    {
        Capacity = capacity;
        buffer = new T[capacity];
        head = 0;
        tail = 0;
        count = 0;
    }

    public void Write(T item)
    {
        if (IsFull)
            throw new InvalidOperationException("Buffer is full");

        buffer[tail] = item;
        tail = (tail + 1) % Capacity;
        count++;
    }

    public void Overwrite(T item)
    {
        if (IsFull)
        {
            buffer[head] = item;      
            head = (head + 1) % Capacity;
            tail = head;  // optional: ensure tail stays consistent
        }
        else
        {
            Write(item);
        }
    }

    public T Read()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Buffer is empty");

        T value = buffer[head];
        buffer[head] = default(T); // optional
        head = (head + 1) % Capacity;
        count--;
        return value;
    }

    public void Clear()
    {
        head = 0;
        tail = 0;
        count = 0;
        Array.Clear(buffer, 0, buffer.Length); // optional
    }
}