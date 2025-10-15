class Program
{
    //İstifadəçidən bir ad al və onu həm böyük, həm də kiçik hərflərlə ekrana çıxart.


    // static void Main()
    // {
    //     Console.Write("Ad daxil et: ");
    //     string ad = Console.ReadLine();

    //     Console.WriteLine("Böyük hərflərlə: " + ad.ToUpper());
    //     Console.WriteLine("Kiçik hərflərlə: " + ad.ToLower());
    // }


    //İstifadəçidən bir cümlə və bir söz al. Əgər həmin söz cümlədə varsa, "Tapıldı", yoxdursa "Tapılmadı" yazdır.

    // static void Main()
    // {
    //     Console.Write("Cümlə daxil et: ");
    //     string cumle = Console.ReadLine();

    //     Console.Write("Axtarılacaq sözü daxil et: ");
    //     string soz = Console.ReadLine();

    //     if (cumle.Contains(soz))
    //     {
    //         Console.WriteLine("Tapıldı");
    //     }
    //     else
    //     {
    //         Console.WriteLine("Tapılmadı");
    //     }
    // }



    //İstifadəçidən bir söz al və yoxla: "Di" ilə başlayırmı? "eva" ilə bitir?

    //  static void Main()
    // {
    //     Console.Write("Söz daxil et: ");
    //     string soz = Console.ReadLine();

    //     if (soz.StartsWith("Di"))
    //     {
    //         Console.WriteLine("Söz 'Di' ilə başlayır.");
    //     }
    //     else
    //     {
    //         Console.WriteLine("Söz 'Di' ilə başlamır.");
    //     }

    //     if (soz.EndsWith("eva"))
    //     {
    //         Console.WriteLine("Söz 'eva' ilə bitir.");
    //     }
    //     else
    //     {
    //         Console.WriteLine("Söz 'eva' ilə bitmir.");
    //     }
    // }




    //İstifadəçidən bir söz al və həmin sözdəki bütün "a" hərflərini "e" ilə əvəz et.



    // static void Main()
    // {
    //     Console.Write("Söz daxil et: ");
    //     string soz = Console.ReadLine();

    //     string yeniSoz = soz.Replace("a", "e");

    //     Console.WriteLine("Nəticə: " + yeniSoz);
    // }






    //İstifadəçidən bir söz al və ilk 3 hərfini ekrana yazdır.

    //  static void Main()
    // {
    //     Console.Write("Söz daxil et: ");
    //     string soz = Console.ReadLine();

    //     if (soz.Length >= 3)
    //     {
    //         string ilkUcHerf = soz.Substring(0, 3);
    //         Console.WriteLine("İlk 3 hərf: " + ilkUcHerf);
    //     }
    //     else
    //     {
    //         Console.WriteLine("Söz 3 hərfdən qısadır.");
    //     }
    // }




    //Verilən cümlədə 'a' hərfinin olub-olmadığını və ilk indeksini tap. Mən proqramlaşdırma tələbəsiyəm."

    // static void Main()
    // {
    //     Console.Write("Cümlə daxil et: ");
    //     string cumle = Console.ReadLine();

    //     if (cumle.Contains("a"))
    //     {
    //         int indeks = cumle.IndexOf("a");
    //         Console.WriteLine("'a' hərfi cümlədə var.");
    //         Console.WriteLine("İlk 'a' hərfinin indeksi: " + indeks);
    //     }
    //     else
    //     {
    //         Console.WriteLine("'a' hərfi cümlədə yoxdur.");
    //     }
    // }


    //İstifadəçidən alınan mətndə əvvəldə və sonda boşluq varsa, onları sil və təmiz mətni ekrana çıxart.

    //  static void Main()
    // {
    //     Console.Write("Mətn daxil et: ");
    //     string metn = Console.ReadLine();

    //     string temizMetn = metn.Trim();

    //     Console.WriteLine("Təmiz mətn: '" + temizMetn + "'");
    // }




    //Verilmiş cümləni vergülə görə böl və hissələri ayrı-ayrı göstər. "Proqramlaşdırma düşünməyi öyrədir."  

    //  static void Main()
    // {
    //     Console.Write("Cümlə daxil et: ");
    //     string cumle = Console.ReadLine();

    //     string[] hisseler = cumle.Split(',');

    //     Console.WriteLine("Cümlənin hissələri:");
    //     foreach (string hisse in hisseler)
    //     {
    //         Console.WriteLine(hisse.Trim());
    //     }
    // }


    //Aşağıdakı adlar arrayini "-" ilə birləşdir və ekrana çıxart: string[] adlar = { "Aylin", "Murad", "Aynur", "Leyla", "Aypara", "Elnar"}


    // static void Main()
    // {
    //     string[] adlar = { "Aylin", "Murad", "Aynur", "Leyla", "Aypara", "Elnar" };

    //     string netice = string.Join("-", adlar);

    //     Console.WriteLine("Birləşmiş adlar: " + netice);
    // }



    //İki sözün eyni olub-olmadığını yoxlayan proqram yaz. Eyni olduqda "Eynidir", fərqlidirsə "Fərqlidir" çıxartsın.

    //   static void Main()
    // {
    //     Console.Write("Birinci sözü daxil et: ");
    //     string soz1 = Console.ReadLine();

    //     Console.Write("İkinci sözü daxil et: ");
    //     string soz2 = Console.ReadLine();

    //     if (soz1.Equals(soz2))
    //     {
    //         Console.WriteLine("Eynidir");
    //     }
    //     else
    //     {
    //         Console.WriteLine("Fərqlidir");
    //     }
    // }
    
}