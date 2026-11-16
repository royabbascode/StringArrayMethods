


#region task1

//İstifadəçidən e-mail ünvanı daxil etməsini istəyin. Ünvanın @ simvolunu ehtiva
//etdiyini və .com ilə bitdiyini yoxlayın.

//Console.Write("E-mailinizi daxil edin: ");
//string email = Console.ReadLine();

//if(email.Contains("@") && email.EndsWith(".com"))
//{
//    Console.WriteLine("Giris ugurludur!");
//}
//else
//{
//    Console.WriteLine("Email sehvdir!");
//}

#endregion



#region task2

//İstifadəçidən cümlə və dəyişdiriləcək söz daxil etməsini istəyin. Həmin sözün bütün
//uyğun hissələrini başqa sözlə əvəz edin.

//Console.Write("Cumle daxil edin: ");
//string sentence = Console.ReadLine();

//Console.Write("Deyisdirilecek soz daxil edin: ");
//string oldWord = Console.ReadLine();

//Console.Write("Yeni soz daxil edin: ");
//string newWord = Console.ReadLine();

//string result = sentence.Replace(oldWord, newWord);

//Console.WriteLine("Result: " + result);

#endregion



#region task3

//İstifadəçidən ad və soyad daxil etməsini istəyin. Adın ilk 3 hərfini və soyadın ilk 3
//hərfini birləşdirərək kiçik hərflərlə username yaradın. Hər iki hissənin ən azı 3
//simvoldan ibarət olduğunu yoxlayın.

//Console.Write("Adinizi daxil edin: ");
//string name = Console.ReadLine();

//Console.Write("Soyadinizi daxil edin: ");
//string surName = Console.ReadLine();

//if(name.Length >= 3 && surName.Length >= 3)
//{
//    string username = name.Substring(0, 3) + surName.Substring(0, 3);
//    Console.Write("Username: " + username.ToLower());
//}
//else
//{
//    Console.WriteLine("min 3 herf olmalidir!");
//}   

#endregion



#region task4

//Tam ədədlərdən ibarət massiv verilir. Massivdə birdən çox rast gəlinən ədədləri
//tapın. Hər təkrarlanan ədəd nəticədə yalnız bir dəfə göstərilməlidir.
// Massiv: { 3, 7, 3, 9, 7, 5, 3 }

//int[] numbers = { 3, 7, 3, 9, 7, 5, 3 };

//string result = "";

//for (int i = 0; i < numbers.Length; i++)
//{
//    int count = 0;

//    for (int j = 0; j < numbers.Length; j++)
//    {
//        if (numbers[i] == numbers[j])
//        {
//            count++;
//        }
//    }

//    if (count > 1 && !result.Contains(numbers[i].ToString()))
//    {
//        result += numbers[i] + " ";
//    }
//}

//Console.WriteLine(result);

#endregion



#region task5

//Tam ədədlərdən ibarət massiv verilir. Massivdəki bütün mənfi ədədləri 0 ilə əvəz edin
//və yenilənmiş massivi ekrana çıxarın.
// Massiv: { 5, -3, 8, -1, 12, -7 }

//int[] numbers = { 5, -3, 8, -1, 12, -7 };

//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] < 0)
//    {
//        numbers[i] = 0;
//    }
//}

//Console.WriteLine(string.Join(", ", numbers));

#endregion



#region task6

//İstifadəçidən bir mətn daxil etməsini istəyin. Mətnin soldan sağa və sağdan sola eyni
//oxunub-oxunmadığını müəyyən edin. Böyük və kiçik hərfləri nəzərə almayın.
// Nümunə: "Level";

//Console.Write("Metn daxil edin: ");
//string text = Console.ReadLine();

//text = text.ToLower();

//char[] reverse = text.ToCharArray();
//Array.Reverse(reverse);
//string reversedText = new string(reverse);

//if(text == reversedText)
//{
//    Console.WriteLine("polindrom");
//}
//else
//{
//    Console.WriteLine("polindrom deyil");
//}

#endregion



#region task7

//İki tam ədəd massivi verilir. Massivlərin element sayını və elementlərin ardıcıllığını
//müqayisə edin.
// Massiv 1: { 2, 4, 6, 8 }
// Massiv 2: { 2, 4, 6, 8 }

//int[] array1 = { 2, 4, 6, 8 };
//int[] array2 = { 2, 4, 6, 8 };

//if (array1.Length == array2.Length &&
//    array1.SequenceEqual(array2))
//{
//    Console.WriteLine("Massivler eynidir.");
//}
//else
//{
//    Console.WriteLine("Massivler eyni deyil");
//}

#endregion



#region task8

//Tam ədədlərdən ibarət massiv verilir. Müsbət ədədləri bir massivə, mənfi ədədləri
//başqa massivə yerləşdirin. Sıfır heç birinə daxil edilməməlidir.

// Massiv: { -4, 8, -2, 15, 0, -7, 3 }

//int[] numbers = { -4, 8, -2, 15, 0, -7, 3 };

//int[] positiveNumbers = Array.FindAll(numbers, x => x > 0);
//int[] negativeNumbers = Array.FindAll(numbers, x => x < 0);

//Console.WriteLine("Musbet: " + string.Join(", ", positiveNumbers));
//Console.WriteLine("Menfi: " + string.Join(", ", negativeNumbers));

#endregion



#region task9

//Tam ədədlərdən ibarət massiv verilir. Bütün elementlərin müsbət olub-olmadığını
//yoxlayın. Əlavə olaraq massivdə ən azı bir cüt ədədin olub-olmadığını müəyyən edin.

// Massiv: { 3, 7, 12, 5, 9 }

//int[] numbers = { 3, 7, 12, 5, 9 };

//bool allPositive = Array.TrueForAll(numbers, x => x > 0);

//bool hasEven = Array.Exists(numbers, x => x % 2 == 0);

//Console.WriteLine("musbet: " + allPositive);
//Console.WriteLine("en azi bir cut: " + hasEven);

#endregion