using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProiectBanca.Data;
using ProiectBanca.Models;
using ProiectBanca.Services;

namespace ProiectBanca.Controllers;
[ApiController]
[Route("api/banca")]

public class UtilizatoriController : ControllerBase
{
    private readonly IServiceUtilizatori _service;

    public UtilizatoriController(IServiceUtilizatori service)
    {
        _service = service;
    }

    [HttpPost("adaugare/useri")]
    public void AddUsers(ModelUtilizator model)
    {
         _service.AddUsers(model);
    }
    [HttpDelete("sterge/useri/{id}/{nume}/{prenume}")]
    public ActionResult<bool> stergeUtil(int id, string nume, string prenume)
    {
        var user =_service.DeleteUsers(id, nume, prenume);
        if(user == false)
        {
            return NotFound("A aparut o eroare, utilizatorul nu exista sau datele sunt gresite!");
        }
        return Ok(user);
    }

    [HttpGet]
    public List<ModelUtilizator> ShowAllUsers()
    {
        return _service.ShowAllUsers();
    }

    [HttpGet("user/{id}/{iban}")]
    public ActionResult<ModelUtilizator> userById(int id, string iban)
    {
        var user = _service.ShowUsersByIban(id, iban);
     
       if(user == null)
        {
            return NotFound("Utilizatorul nu a putut fi gasit");
        }
        return Ok(user);
      
    }
    [HttpPut("Depunere/{id}/{nume}")]
    public ActionResult<bool> Depunere(int id, string nume, decimal suma)
    {
        
        var user =_service.DepunereNumerar( id,  nume,  suma);
        if(user == false)
        {
            return NotFound("Userul nu a fost gasit!");
        }
        return Ok(user);
    }

    [HttpPut("Retragere/{id}/{nume}")]
    public ActionResult<bool> RetragereNumerar(int id, string nume, decimal suma)
    {
        var user = _service.RetragereNumerar(id, nume, suma);
        if(user == false)
        {
            return NotFound("Nu s-a putut efectua retragerea");
        }
        return Ok("Retragere efectuata cu succes");
    }

    [HttpPut("TranferBancar")]

    public ActionResult<bool> TranferBancar(int idTrimit, string numeTrimit,string ibanTrimit, int idPrimit, string numePrimit, string ibanPrimit , decimal suma)
    {
        var transfer = _service.TransferBancar(idTrimit, numeTrimit, ibanTrimit, idPrimit, numePrimit, ibanPrimit, suma);
        if(transfer == false)
        {
            return NotFound("Tranferul nu s-a efectuat, va rugam incercati din nou");
        }
        return Ok("Transferul este efectuat cu succes!");

    }

    [HttpGet("Login/{email}/{parola}")]
    public ActionResult<ModelUtilizator> Login(string email, string parola)
    {
        var user = _service.Login(email, parola);
        if(user == null)
    {
                return NotFound("Email sau parola gresita!");
    }
    return Ok(user);
            
    }

    [HttpPost("Inregistrare/Useri")]
    public ActionResult<ModelUtilizator> Inregistrare(string nume, string prenume, string email, string parola)
    {
        var userInregistrare = _service.Inregistrare(nume, prenume, email, parola);
        if(userInregistrare == null)
        {
            return BadRequest("Nu s-a putut efectua inregistrarea");
        }
        return Ok(userInregistrare);
    }

    [HttpPut("Convertire")]
    public ActionResult<bool> Convertire(int id, string monedaConvertita,string monedaAleasa, decimal suma )
    {
        var user = _service.Convertire(id, monedaConvertita, monedaAleasa, suma);

        if(user == false)
        {
        return NotFound("Cornvertirea nu s-a putut efectua");   
        }
        return Ok("Convertire efecutata cu succes");

    }
}