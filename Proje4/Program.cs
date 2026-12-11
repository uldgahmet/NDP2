<<<<<<< HEAD
﻿using System.Collections;
using Proje4;

HashTablo tablo = new HashTablo();
tablo.Ekle("ad", "Ahmet");
tablo.Ekle("bolum", "Yazılım Mühendisliği");
Console.WriteLine($"Eleman sayısı: {tablo.ElemanSayisi}");

foreach (DictionaryEntry item in tablo)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}
=======
﻿Console.WriteLine("Hello, World!");
>>>>>>> 476cd18fff2240094528eb121d7a90227e69db1b
