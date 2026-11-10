//#region Tapshiriqlar FlowChart- Algoritms
//Tapshiriq1();
//Tapshiriq2();
//Tapshiriq3();
//Tapshiriq4();
//Tapshiriq5();
//Tapshiriq6();
//Tapshiriq7();
//Tapshiriq8();
//Tapshiriq9();




//// 1. Iki ededin cemi
//void Tapshiriq1()
//{
//	Console.WriteLine("1-ci tapshiriq");
//	Console.Write("Birinci ededi daxil edin: ");
//	int eded1 = Convert.ToInt32(Console.ReadLine());
//	Console.Write("Ikinci ededi daxil edin: ");
//	int eded2 = Convert.ToInt32(Console.ReadLine());

//	int cem = eded1 + eded2;
//	Console.WriteLine("Cemi: " + cem);
//	Console.WriteLine();
//}

//// 2. Duzbucaqlinin sahesi ve perimetri
//void Tapshiriq2()
//{
//	Console.WriteLine("2-ci tapshiriq");
//	Console.Write("Uzunlugu daxil edin: ");
//	double uzunluq = Convert.ToDouble(Console.ReadLine());
//	Console.Write("Eni daxil edin: ");
//	double en = Convert.ToDouble(Console.ReadLine());

//	double sahe = uzunluq * en;
//	double perimetr = 2 * (uzunluq + en);
//	Console.WriteLine("Sahe: " + sahe);
//	Console.WriteLine("Perimetr: " + perimetr);
//	Console.WriteLine();
//}

//// 3. Ucreqemli ededin reqemlerinin cemi
//void Tapshiriq3()
//{
//	Console.WriteLine("3-cu tapshiriq");
//	Console.Write("Ucreqemli eded daxil edin: ");
//	int eded = Convert.ToInt32(Console.ReadLine());

//	int yuzluk = eded / 100;
//	int onluq = eded / 10 % 10;
//	int teklik = eded % 10;
//	int cem = yuzluk + onluq + teklik;

//	Console.WriteLine(yuzluk + " + " + onluq + " + " + teklik + " = " + cem);
//	Console.WriteLine();
//}

//// 4. Hem 3-e, hem 7-ye bolunur?
//void Tapshiriq4()
//{
//	Console.WriteLine("4-cu tapshiriq");
//	Console.Write("n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());

//	if (n % 3 == 0 && n % 7 == 0)
//	{
//		Console.WriteLine("Eded hem 3-e, hem de 7-ye qaliqsiz bolunur");
//	}
//	else
//	{
//		Console.WriteLine("Eded hem 3-e, hem de 7-ye qaliqsiz bolunmur");
//	}
//	Console.WriteLine();
//}

//// 5. Her iki eded cutdurse cemi
//void Tapshiriq5()
//{
//	Console.WriteLine("5-ci tapshiriq");
//	Console.Write("n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());
//	Console.Write("m ededini daxil edin: ");
//	int m = Convert.ToInt32(Console.ReadLine());

//	if (n % 2 == 0 && m % 2 == 0)
//	{
//		Console.WriteLine("Cemi: " + (n + m));
//	}
//	else
//	{
//		Console.WriteLine("Her iki eded cut deyil");
//	}
//	Console.WriteLine();
//}

//// 6. n ve m arasindaki tek ededlerin sayi (n ve m daxil deyil)
//void Tapshiriq6()
//{
//	Console.WriteLine("6-ci tapshiriq");
//	Console.Write("n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());
//	Console.Write("m ededini daxil edin (n-den boyuk): ");
//	int m = Convert.ToInt32(Console.ReadLine());

//	int say = 0;
//	for (int i = n + 1; i < m; i++)
//	{
//		if (i % 2 != 0)
//		{
//			say++;
//		}
//	}
//	Console.WriteLine("Tek ededlerin sayi: " + say);
//	Console.WriteLine();
//}

//// 7. Hem 2-ye, hem 5-e bolunur?
//void Tapshiriq7()
//{
//	Console.WriteLine("7-ci tapshiriq");
//	Console.Write("n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());

//	if (n % 2 == 0 && n % 5 == 0)
//	{
//		Console.WriteLine("Eded hem 2-ye, hem de 5-e qaliqsiz bolunur");
//	}
//	else
//	{
//		Console.WriteLine("Eded hem 2-ye, hem de 5-e qaliqsiz bolunmur");
//	}
//	Console.WriteLine();
//}

//// 8. Her iki eded tekdirse hasili
//void Tapshiriq8()
//{
//	Console.WriteLine("8-ci tapshiriq");
//	Console.Write("n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());
//	Console.Write("m ededini daxil edin: ");
//	int m = Convert.ToInt32(Console.ReadLine());

//	if (n % 2 != 0 && m % 2 != 0)
//	{
//		Console.WriteLine("Hasili: " + (n * m));
//	}
//	else
//	{
//		Console.WriteLine("Her iki eded tek deyil");
//	}
//	Console.WriteLine();
//}

//// 9. n ve m arasindaki cut ededlerin cemi (n ve m daxil deyil)
//void Tapshiriq9()
//{
//	Console.WriteLine("9-cu tapshiriq");
//	Console.Write("n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());
//	Console.Write("m ededini daxil edin (n-den boyuk): ");
//	int m = Convert.ToInt32(Console.ReadLine());

//	int cem = 0;
//	for (int i = n + 1; i < m; i++)
//	{
//		if (i % 2 == 0)
//		{
//			cem = cem + i;
//		}
//	}
//	Console.WriteLine("Cut ededlerin cemi: " + cem);
//	Console.WriteLine();
//}

//#endregion



//#region Loop-Condition


//Flowchart1();
//Flowchart2();
//Flowchart3();
//Flowchart4();
//Flowchart5();
//Flowchart6();
//Flowchart7();
//Flowchart8();
//Flowchart9();
//Flowchart10();
//Flowchart11();
//Flowchart12();

//// ---------------- IF / ELSE ----------------

//// 1. Alish-veris ve pulun catmasi
//void Flowchart1()
//{
//	Console.WriteLine("Flowchart 1");
//	Console.Write("Mehsulun qiymetini daxil edin: ");
//	double qiymet = Convert.ToDouble(Console.ReadLine());
//	Console.Write("Alicinin verdiyi pulu daxil edin: ");
//	double pul = Convert.ToDouble(Console.ReadLine());

//	if (pul >= qiymet)
//	{
//		Console.WriteLine("Qaytarilacaq mebleg: " + (pul - qiymet));
//	}
//	else
//	{
//		Console.WriteLine("Catismayan mebleg: " + (qiymet - pul));
//	}
//	Console.WriteLine();
//}

//// 2. Kinoya bilet
//void Flowchart2()
//{
//	Console.WriteLine("Flowchart 2");
//	Console.Write("Yasi daxil edin: ");
//	int yas = Convert.ToInt32(Console.ReadLine());

//	if (yas < 12)
//	{
//		Console.WriteLine("Biletin qiymeti: 5 manat");
//	}
//	else
//	{
//		Console.WriteLine("Biletin qiymeti: 8 manat");
//	}
//	Console.WriteLine();
//}

//// 3. Imtahan neticesi
//void Flowchart3()
//{
//	Console.WriteLine("Flowchart 3");
//	Console.Write("Bali daxil edin (0-100): ");
//	int bal = Convert.ToInt32(Console.ReadLine());

//	if (bal >= 51)
//	{
//		Console.WriteLine("Kecdi");
//	}
//	else
//	{
//		Console.WriteLine("Kesildi");
//	}
//	Console.WriteLine();
//}

//// 4. Pulsuz catdirilma
//void Flowchart4()
//{
//	Console.WriteLine("Flowchart 4");
//	Console.Write("Sifarisin meblegini daxil edin: ");
//	double mebleg = Convert.ToDouble(Console.ReadLine());

//	if (mebleg >= 50)
//	{
//		Console.WriteLine("Catdirilma pulsuzdur");
//		Console.WriteLine("Yekun mebleg: " + mebleg);
//	}
//	else
//	{
//		double yekun = mebleg + 5;
//		Console.WriteLine("Catdirilma 5 manatdir");
//		Console.WriteLine("Yekun mebleg: " + yekun);
//	}
//	Console.WriteLine();
//}

//// 5. Müsbet, menfi, yoxsa sifir?
//void Flowchart5()
//{
//	Console.WriteLine("Flowchart 5");
//	Console.Write("Tam eded daxil edin: ");
//	int eded = Convert.ToInt32(Console.ReadLine());

//	if (eded > 0)
//	{
//		Console.WriteLine("Eded musbetdir");
//	}
//	else if (eded < 0)
//	{
//		Console.WriteLine("Eded menfidir");
//	}
//	else
//	{
//		Console.WriteLine("Eded sifirdir");
//	}
//	Console.WriteLine();
//}

//// ---------------- DOVR (LOOP) ----------------

//// 6. Ardicil ededler
//void Flowchart6()
//{
//	Console.WriteLine("Flowchart 6");
//	Console.Write("Musbet n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());

//	for (int i = 1; i <= n; i++)
//	{
//		Console.WriteLine(i);
//	}
//	Console.WriteLine();
//}

//// 7. Ededlerin cemi
//void Flowchart7()
//{
//	Console.WriteLine("Flowchart 7");
//	Console.Write("Musbet n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());

//	int cem = 0;
//	for (int i = 1; i <= n; i++)
//	{
//		cem = cem + i;
//	}
//	Console.WriteLine("1-den " + n + "-e qeder ededlerin cemi: " + cem);
//	Console.WriteLine();
//}

//// 8. Vurma cedveli
//void Flowchart8()
//{
//	Console.WriteLine("Flowchart 8");
//	Console.Write("Bir tam eded daxil edin: ");
//	int eded = Convert.ToInt32(Console.ReadLine());

//	for (int i = 1; i <= 10; i++)
//	{
//		Console.WriteLine(eded + " * " + i + " = " + (eded * i));
//	}
//	Console.WriteLine();
//}

//// 9. Heftelik kitab oxuma
//void Flowchart9()
//{
//	Console.WriteLine("Flowchart 9");
//	int cem = 0;

//	for (int gun = 1; gun <= 7; gun++)
//	{
//		Console.Write(gun + "-ci gun oxunan sehife sayi: ");
//		int sehife = Convert.ToInt32(Console.ReadLine());
//		cem = cem + sehife;
//	}
//	Console.WriteLine("Hefte erzinde oxunan sehifelerin umumi sayi: " + cem);
//	Console.WriteLine();
//}

//// 10. Geri sayim
//void Flowchart10()
//{
//	Console.WriteLine("Flowchart 10");
//	Console.Write("Musbet n ededini daxil edin: ");
//	int n = Convert.ToInt32(Console.ReadLine());

//	for (int i = n; i >= 1; i--)
//	{
//		Console.WriteLine(i);
//	}
//	Console.WriteLine();
//}

//// ---------------- IF / ELSE VE DOVR ----------------

//// 11. Sinifde imtahan neticeleri
//void Flowchart11()
//{
//	Console.WriteLine("Flowchart 11");
//	Console.Write("Telebe sayini daxil edin: ");
//	int telebeSayi = Convert.ToInt32(Console.ReadLine());

//	int kecen = 0;
//	int kesilen = 0;

//	for (int i = 1; i <= telebeSayi; i++)
//	{
//		Console.Write(i + "-ci telebenin bali (0-100): ");
//		int bal = Convert.ToInt32(Console.ReadLine());

//		if (bal >= 51)
//		{
//			kecen++;
//		}
//		else
//		{
//			kesilen++;
//		}
//	}
//	Console.WriteLine("Kecen telebelerin sayi: " + kecen);
//	Console.WriteLine("Kesilen telebelerin sayi: " + kesilen);
//	Console.WriteLine();
//}

//// 12. Musbet ededlerin cemi
//void Flowchart12()
//{
//	Console.WriteLine("Flowchart 12");
//	Console.Write("Nece eded daxil edilecek: ");
//	int n = Convert.ToInt32(Console.ReadLine());

//	int cem = 0;
//	for (int i = 1; i <= n; i++)
//	{
//		Console.Write(i + "-ci tam ededi daxil edin: ");
//		int eded = Convert.ToInt32(Console.ReadLine());

//		if (eded > 0)
//		{
//			cem = cem + eded;
//		}
//	}
//	Console.WriteLine("Musbet ededlerin cemi: " + cem);
//	Console.WriteLine();
//}

//#endregion




#region Qalan tapshiriqlar
Elave7();
Elave8();
Elave10();
Elave11();
Elave12();

// 7. Ededi tersine cevir
void Elave7()
{
	Console.WriteLine("Elave 7");
	Console.Write("Musbet tam eded daxil edin: ");
	int eded = Convert.ToInt32(Console.ReadLine());

	int tersi = 0;
	while (eded > 0)
	{
		int reqem = eded % 10;
		tersi = tersi * 10 + reqem;
		eded = eded / 10;
	}
	Console.WriteLine("Tersine eded: " + tersi);
	Console.WriteLine();
}

// 8. Fibonacci ardicilligi
void Elave8()
{
	Console.WriteLine("Elave 8");
	Console.Write("Musbet n ededini daxil edin: ");
	int n = Convert.ToInt32(Console.ReadLine());

	int birinci = 0;
	int ikinci = 1;

	for (int i = 1; i <= n; i++)
	{
		Console.Write(birinci + " ");
		int novbeti = birinci + ikinci;
		birinci = ikinci;
		ikinci = novbeti;
	}
	Console.WriteLine();
	Console.WriteLine();
}

// 10. Siyahidaki en boyuk eded
void Elave10()
{
	Console.WriteLine("Elave 10");
	Console.Write("Nece eded daxil edilecek: ");
	int n = Convert.ToInt32(Console.ReadLine());

	int enBoyuk = 0;
	for (int i = 1; i <= n; i++)
	{
		Console.Write(i + "-ci ededi daxil edin: ");
		int eded = Convert.ToInt32(Console.ReadLine());

		// birinci ededi en boyuk qebul edirik (hamisi menfi olanda da duzgun isleyir)
		if (i == 1)
		{
			enBoyuk = eded;
		}
		else if (eded > enBoyuk)
		{
			enBoyuk = eded;
		}
	}
	Console.WriteLine("En boyuk eded: " + enBoyuk);
	Console.WriteLine();
}

// 11. Cem 100-e catana qeder
void Elave11()
{
	Console.WriteLine("Elave 11");
	int cem = 0;
	int say = 0;

	while (cem < 100)
	{
		Console.Write("Musbet tam eded daxil edin: ");
		int eded = Convert.ToInt32(Console.ReadLine());

		if (eded > 0)
		{
			cem = cem + eded;
			say++;
		}
		else
		{
			Console.WriteLine("Sifir ve menfi ededler qebul edilmir");
		}
	}
	Console.WriteLine("Yekun cem: " + cem);
	Console.WriteLine("Qebul edilen ededlerin sayi: " + say);
	Console.WriteLine();
}

// 12. Sifre ucun uc cehd
void Elave12()
{
	Console.WriteLine("Elave 12");
	string duzgunSifre = "Code123";

	for (int cehd = 1; cehd <= 3; cehd++)
	{
		Console.Write(cehd + "-ci cehd. Sifreni daxil edin: ");
		string sifre = Console.ReadLine();

		if (sifre == duzgunSifre)
		{
			Console.WriteLine("Giris ugurludur");
			Console.WriteLine();
			return;
		}
	}
	Console.WriteLine("Giris bloklandi");
	Console.WriteLine();
}
#endregion