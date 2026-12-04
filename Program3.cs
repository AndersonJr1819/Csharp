using ProjoCaixaEletronico.Modelo;

ContaCorrente cc01 = new ContaCorrente();
cc01.deposito(10_000);
Console.WriteLine("temos isso aqui no momento cumpadi " + cc01.extrato());

cc01.sacar(5_000);
Console.WriteLine("vamos tirar nosso cascalho " + cc01.extrato());