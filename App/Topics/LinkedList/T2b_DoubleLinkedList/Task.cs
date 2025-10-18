namespace App.Topics.LinkedList.T2b_DoubleLinkedList
{
    public class DoubleLinkedList<T>
    {
        public T Value { get; }
        public DoubleLinkedList<T>? Prev { get; private set; }
        public DoubleLinkedList<T>? Next { get; private set; }

        public int Count
        {
            get
            {
                // находим голову списка
                var current = this;
                while (current.Prev != null)
                {
                    current = current.Prev;
                }

                // считаем элементы от головы до хвоста
                int count = 0;
                while (current != null)
                {
                    count++;
                    current = current.Next;
                }
                return count;
            }
        }

        public DoubleLinkedList(T value)
        {
            Value = value;
        }

        public void AddBefore(T value)
        {
            var newNode = new DoubleLinkedList<T>(value);

            // устанавливаем связи для нового узла
            newNode.Prev = Prev;
            newNode.Next = this;

            // обновляем связи соседних узлов
            if (Prev != null)
            {
                Prev.Next = newNode;
            }
            Prev = newNode;
        }

        public void AddAfter(T value)
        {
            var newNode = new DoubleLinkedList<T>(value);

            // устанавливаем связи для нового узла
            newNode.Prev = this;
            newNode.Next = Next;

            // обновляем связи соседних узлов
            if (Next != null)
            {
                Next.Prev = newNode;
            }
            Next = newNode;
        }

        public void AddFirst(T value)
        {
            // находим голову списка
            var head = this;
            while (head.Prev != null)
            {
                head = head.Prev;
            }

            // вставляем перед головой
            head.AddBefore(value);
        }

        public void AddLast(T value)
        {
            // находим хвост списка
            var tail = this;
            while (tail.Next != null)
            {
                tail = tail.Next;
            }

            // вставляем после хвоста
            tail.AddAfter(value);
        }

        public T[] ToArray()
        {
            // находим голову списка
            var head = this;
            while (head.Prev != null)
            {
                head = head.Prev;
            }

            // собираем элементы от головы к хвосту
            var result = new T[Count];
            var current = head;
            int index = 0;

            while (current != null)
            {
                result[index++] = current.Value;
                current = current.Next;
            }

            return result;
        }
    }
}
