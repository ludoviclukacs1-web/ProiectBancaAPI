using Microsoft.AspNetCore.Mvc;
using ProiectBanca.Models;

namespace ProiectBanca.Services;

public interface IServiceUtilizatori
{
    void AddUsers(ModelUtilizator m);
    bool DeleteUsers(int id, string nume, string prenume);
    List<ModelUtilizator> ShowAllUsers();
    
    ModelUtilizator? ShowUsersByIban(int id, string iban);
    bool DepunereNumerar(int id, string nume, decimal suma);
    bool RetragereNumerar(int id, string nume, decimal suma);
    bool TransferBancar(int IDTransmitator, string numeTransmitator, string ibanTransmitator, int idPrimit, string numePrimit, string ibanPrimit, decimal suma);

    ModelUtilizator? Login(string email, string parola);

    ModelUtilizator?  Inregistrare(string nume, string prenume, string email, string parola);
bool Convertire ( int id ,string monedaConvertita, string monedaAleasa, decimal suma);




}