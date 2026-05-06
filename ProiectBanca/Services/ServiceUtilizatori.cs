using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using ProiectBanca.Models;
using ProiectBanca.Data;
using ProiectBanca.Services;

namespace ProiectBanca.Services;

public class ServiceUtilizatori : IServiceUtilizatori
{
    private readonly UtilizatorContext _context;

    public ServiceUtilizatori(UtilizatorContext context)
    {
        _context = context;
    }

    public void AddUsers(ModelUtilizator m)
    {
        _context.utilizator.Add(m);
        _context.SaveChanges();
    }
    public bool DeleteUsers(int id, string nume, string prenume)
    {
        var user = _context.utilizator.FirstOrDefault(u => u.Id == id && u.Nume == nume && u.Prenume == prenume);
if(user != null)
        {
            _context.utilizator.Remove(user);
            _context.SaveChanges();
            return true;
        }
        return false;
    }

    public List<ModelUtilizator> ShowAllUsers()
    {
        return _context.utilizator.ToList();
    }

    public ModelUtilizator? ShowUsersByIban(int id, string iban)
    {
        var user = _context.utilizator.FirstOrDefault(u => u.Id == id &&  u.Iban == iban);
       return user;
    }

    public bool DepunereNumerar(int id, string nume, decimal suma)
    {
        if(suma <= 0)
        {
            return false;
        }
        var user = _context.utilizator.FirstOrDefault(u => u.Id == id && u.Nume == nume);
       
        if(user != null)
        {
            user.Sold += suma;
            _context.SaveChanges();
            return true;
        }
        return false;
    }

    public bool RetragereNumerar(int id, string nume, decimal suma)
    {if(suma <= 0)
        {
            return false;
        }
        var user = _context.utilizator.FirstOrDefault(u => u.Id == id && u.Nume == nume);
        if(user != null)
        {
        if(user.Sold < suma){return false;}
            
                user.Sold -= suma;
                _context.SaveChanges();
                return true;
        }
        return false;
            }

    public bool TransferBancar(int IDTransmitator, string numeTransmitator, string ibanTransmitator, int idPrimit, string numePrimit, string ibanPrimit, decimal suma)
    {
        if(suma <= 0){return false;}
        var userTrimitator = _context.utilizator.FirstOrDefault(u => u.Id == IDTransmitator && u.Nume == numeTransmitator && u.Iban == ibanTransmitator);
        var userPrimitor = _context.utilizator.FirstOrDefault(u => u.Id == idPrimit && u.Nume == numePrimit && u.Iban == ibanPrimit);

        if(userTrimitator != null && userPrimitor != null)
        {if(userTrimitator.Sold < suma)
        {
            return false;
        }
            userTrimitator.Sold -= suma;
            userPrimitor.Sold += suma;
            _context.SaveChanges();
            return true;
        }
        return false;
         }

    public ModelUtilizator? Login(string email, string parola)
    {
        var login = _context.utilizator.FirstOrDefault(u => u.Email == email && u.Parola == parola);
       
       return login;
    }

    public ModelUtilizator? Inregistrare(string nume, string prenume, string email, string parola)
    {
        bool esteUnic = false;
        var userNou = _context.utilizator.FirstOrDefault(u => u.Email == email);
        if(userNou != null)
        {
            return null;
        }
var ibanNou = "";
        Random rand = new Random();

        while(esteUnic == false)
        {
        var numarAleatoriu = rand.Next(10000000, 99999999).ToString();
         ibanNou = "RO" + numarAleatoriu;


    var ibanExistent = _context.utilizator.FirstOrDefault(u => u.Iban == ibanNou);

    if(ibanExistent == null)
        {
            esteUnic = true;
        }
        }

        ModelUtilizator user = new ModelUtilizator
        {
            Nume = nume,
            Prenume = prenume,
            Email = email, 
            Parola = parola, 
            Iban = ibanNou,
            Exista = true, 
            Sold = 0

        };

        _context.utilizator.Add(user);
        _context.SaveChanges();
        return user;
    }
        
    

    public bool Convertire(int id, string monedaConvertita , string monedaAleasa, decimal suma)
    { if(suma <= 0)
        {
            return false;
        }
        var user = _context.utilizator.FirstOrDefault(u => u.Id == id);
        if(user == null)
        {
            return false;
        }
        monedaAleasa = monedaAleasa.ToUpper();
        monedaConvertita = monedaConvertita.ToUpper();
        if(monedaConvertita == "RON" && monedaAleasa == "EURO")
        { if(user.Sold < suma){return false;}
            user.Sold -= suma; 
            user.SoldEuro += (suma / 5m);
        }
         if(monedaConvertita == "EURO" && monedaAleasa == "RON")
        { if(user.SoldEuro < suma){return false;}
            user.SoldEuro -= suma; 
            user.Sold += (suma * 5m);
        }
         if(monedaConvertita == "LIRE" && monedaAleasa == "RON")
        { if(user.SoldLireSterline < suma){return false;}
            user.SoldLireSterline -= suma; 
            user.Sold += (suma *  6m);
        }
        if(monedaConvertita == "RON" && monedaAleasa == "LIRE")
        {  if(user.Sold < suma){return false;}
            user.Sold -= suma; 
            user.SoldLireSterline += (suma / 6m);
        }

        if(monedaConvertita == "EURO" && monedaAleasa == "LIRE")
        {  if(user.SoldEuro < suma){return false;}
            user.SoldEuro -= suma; 
            user.SoldLireSterline += (suma * 0.85m);
        }
          if(monedaConvertita == "LIRE" && monedaAleasa == "EURO")
        {  if(user.SoldLireSterline < suma){return false;}
            user.SoldLireSterline -= suma; 
            user.SoldEuro += (suma * 1.18m);
        }
        _context.SaveChanges();
        return true;


       
    }
}

  

    
