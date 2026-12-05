namespace System.Collections.Generic;

public static class StackExtensions
{
    extension<T>(Stack<T> stack)
    {
        public IEnumerable<T> PopMultiple(int quantity)
        {
            foreach (var i in quantity)
                yield return stack.Pop();
        }
    }
}
