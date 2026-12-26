Dictionary<string, int> students =
    new Dictionary<string, int>();

students.Add("Ayca", 80);
students.Add("Deniz", 90);
students["Ayca"] = 100;
students["Ece"] = 75;

students.Remove("Deniz");

Console.WriteLine(students.Count);
Console.WriteLine(students["Ayca"]);
Console.WriteLine(students.ContainsKey("Deniz"));


**Ekran Çıktısı:**  
**Benim cevabım** *students.Count=2   students["Ayca"]=100   students.ContainsKey("Deniz")=false*
**Doğru cevap** *students.Count=2   students["Ayca"]=100   students.ContainsKey("Deniz")=false*



