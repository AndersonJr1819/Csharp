//Aprendendo listas em c#

//List<int> numeros = new List<int>();

//numeros.Add(123);
//numeros.Add(14);
//numeros.Add(2024);
//numeros.Add(72);

//Console.WriteLine(numeros.Average()); // Media
//Console.WriteLine(numeros.Count()); // Numero de elemntos
//Console.WriteLine(numeros.Max()); // Maior Numero
//Console.WriteLine(numeros.Min()); // Menor Numero
//Console.WriteLine(numeros.Sum()); // Soma
//Console.WriteLine("-------------------------------------");
//int total = 0;
//foreach (int i in numeros )
//{
//    total += i;
//}

//float media = total / numeros.Count;
//Console.WriteLine(media);

//Exercio 1 

List<string> produtos = new List<string>();
//var produtos = new List<string>(); tamebm da para usar este metodos

for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"Digite o nome do {i + 1}º produto:");
    string nome = Console.ReadLine();
    produtos.Add(nome);
}

Console.WriteLine("Produtos selecionados:");
foreach (string produto in produtos)
{
    Console.WriteLine($"{produto}");
}

Console.WriteLine($"Quantidade total de produtos: {produtos.Count}");

// Exercico 2 

//List<int> numeros = new List<int>();
//for (int i = 0; i < 10; i++)
//{
//    Console.WriteLine($"Digite o {i} número:");
//    int numero = int.Parse(Console.ReadLine());
//    numeros.Add(numero);
//}
//Console.WriteLine("Numeros selecionados");
//foreach (int n in numeros)
//{
//    Console.WriteLine($"=> {n}");
//}
//Console.WriteLine("----- na ordem crescente --------");
//Console.WriteLine(string.Join("\n", numeros.Order()));

//Console.WriteLine("----- na ordem decrescente --------");
//Console.WriteLine(string.Join("\n", numeros.OrderDescending()));

// Exercicio 3 


