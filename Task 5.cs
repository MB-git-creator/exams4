//exam
//Task 5
// Stack<int> stack = new Stack<int>();
// try
// {
//     stack.Push(10);
//     stack.Push(15);
//     stack.Push(20);
//     System.Console.WriteLine("Peek: " + stack.Peek());
//     System.Console.WriteLine("Pop: " + stack.Pop());
//     System.Console.WriteLine("Pop: " + stack.Pop());
//     System.Console.WriteLine("Pop: " + stack.Pop());
//     System.Console.WriteLine("Pop: " + stack.Pop()); 
// }
// catch (InvalidOperationException ex)
// {
//     System.Console.WriteLine("Ошибка: " + ex.Message);
// }
// Stack<string> stack2 = new Stack<string>();
// try
// {
//     stack2.Push("hallo");
//     stack2.Push("hello");
//     stack2.Push("hi");
//     System.Console.WriteLine("Peek: " + stack2.Peek());
//     System.Console.WriteLine("Pop: " + stack2.Pop());
//     System.Console.WriteLine("Pop: " + stack2.Pop());
// }
// catch (InvalidOperationException ex)
// {
//     System.Console.WriteLine("Ошибка: " + ex.Message);
// }
// public class Stack<T>
// {
//     private List<T> _list = new List<T>();
//     public void Push(T item)
//     {
//         _list.Add(item);
//     }
//     public T Pop()
//     {
//         if (_list.Count == 0)
//             throw new InvalidOperationException("стек пустой");

//         T item = _list[_list.Count - 1];
//         _list.RemoveAt(_list.Count - 1);
//         return item;
//     }
//     public T Peek()
//     {
//         if (_list.Count == 0)
//             throw new InvalidOperationException("стек пустой");

//         return _list[_list.Count - 1];
//     }
//     public int Count => _list.Count;
// }
