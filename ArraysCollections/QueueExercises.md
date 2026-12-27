Queue<string> customers = new Queue<string>();   FIFO

customers.Enqueue("Ayca");
customers.Enqueue("Deniz");
customers.Enqueue("Ece");

Console.WriteLine(customers.Dequeue());

customers.Enqueue("Mert");

Console.WriteLine(customers.Peek());
Console.WriteLine(customers.Count);

**Benim cevabım** *customers.Dequeue() = Ayca  customers.Peek() = Deniz  customers.Count = 3 Kuyruğun son hali: 1.Deniz-2.Ece-3.Mert*
**Doğru cevap** *customers.Dequeue() = Ayca  customers.Peek() = Deniz  customers.Count = 3 Kuyruğun son hali: Deniz-Ece-Mert*