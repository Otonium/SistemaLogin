using System.Security.Policy;
using Microsoft.AspNetCore.Mvc;
using Sistema_Login.Data;
using Sistema_Login.Services;

namespace Sistema_Login.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Entrar(string email, string senha)
        {
            // Verifica se existe espaços em branco ou se está vazio
            if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                ViewBag.Erro = "Email e senha são obrigatórios.";
                return View("Index");
            }

            // Hash da senha digitada
            byte[] senhaDigitadaHash = HashService.GerarHashBytes(senha);

            // Buscar usuario pelo email
            // FirstOrDefault retorna o primeiro registro que encontrar ou null se não encontrar
            var usuario = _context.Usuarios.FirstOrDefault(usuario => usuario.Email == email);

            if(usuario == null)
            {
                ViewBag.Erro = "Usuário não encontrado.";
                return View("Index");
            }

            // Comparar byte a byte as senhas
            //SequencieEqual -> retorna false se qualquer byte estiver diferente
            if(!usuario.SenhaHash.SequenceEqual(senhaDigitadaHash))
            {
                ViewBag.Erro = "Email ou Senha incorreta.";
                return View("Index");
            }

            // Login estiver OK -> salva na sessão
            HttpContext.Session.SetString("UsuarioNome", usuario.NomeCompleto);
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);

            // retorna para a index da home, não da login
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Sair()
        {
            // Limpa a sessão
            HttpContext.Session.Clear();

            // Redireciona para a página de login
            return RedirectToAction("Index", "Login");
        }
    }
}