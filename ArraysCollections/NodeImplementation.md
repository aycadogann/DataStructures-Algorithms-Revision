**Soru 1:**
public class Node
{
    public int Data;            --- düğüm içerisinde saklanacak sayıyı tutar

    public ______ Next;         --- Next, bir sonraki düğümü göstermelidir.Dolayısıyla bir sonraki düğümün referansını tutar.

    public Node(int data)      
    {
        ______ = data;
        Next = ______;
    }
}

**Bu sınıfın amacı nedir?** *Bu kod tek yönlü bağlı liste (Singly Linked List) oluşturmak için 
kullanılan bir Node (düğüm) sınıfıdır.*

Boşluk cevapları:

public Node? Next;
Data = data;
Next = null;

Bağlı listelerde her eleman bir düğümden oluşur. Her düğümün iki temel özelliği vardır:

Data: Düğümün içerisinde saklanan veri.
Next: Bir sonraki düğümün adresini (referansını) tutar.


**Soru 2:**
Node first = new Node(10);
Node second = new Node(20);
Node third = new Node(30);

first.Next = second;
second.Next = third;

Node? current = first;

while (current != null)
{
    Console.WriteLine(current.Data);
    current = ______;
}

**Eksik kodu tamamla** current.Next

**Eksik satır yazılmazsa ne olur?** bir sonraki düğüme geçmez, döngü hiçbir zaman bitmez