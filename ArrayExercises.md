int[] numbers = { 10, 20, 30, 40, 50 };

numbers[1] = numbers[3];    *n[1]=40*
numbers[3] = numbers[0];    *n[3]=10*

foreach (int number in numbers)
{
    Console.Write(number + " ");
}

**Ekran Çıktısı:**  
**Benim cevabım** *[ 10 , 10 , 20 , 10 , 50 ]*
**Benim cevabım** *[ 10 , 40 , 20 , 10 , 50 ]*