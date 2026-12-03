using projLista.Modelo;

MinhaLista lista = new MinhaLista();

lista.Adicionar("Maça");
lista.Adicionar("Pessego");
lista.Adicionar("Manga");
lista.Adicionar("Banana");
lista.Adicionar("Pessego");
lista.Adicionar("Manga");
lista.Adicionar("Banana");
lista.Adicionar("Pessego");
lista.Adicionar("Manga");
lista.Adicionar("Banana");

lista.Remover("Banana");

foreach (var item in lista.Listar())
{
    Console.WriteLine(item);
}
