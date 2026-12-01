using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp4.Services;
namespace PautaKanbanTp4.Pages.Usuario;
using PautaKanbanTp4.Model;
public class IndexModel : PageModel
{
    private readonly UsuarioService _usuarioService;
    public List<Usuario> Usuarios { get; set; } = new();
    
    public IndexModel(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }
    
    public void OnGet()
    {
        Usuarios = _usuarioService.ListarUsuarios();
    }
    
    public IActionResult OnPostRemover(int id)
    {
        bool excluido = _usuarioService.RemoverUsuario(id);

        if (!excluido)
        {
            TempData["Mensagem"] = "Usuário não encontrado.";
            TempData["MensagemTipo"] = "danger";
        }
        else
        {
            TempData["Mensagem"] = "Usuário removido.";
            TempData["MensagemTipo"] = "success";
        }

        return RedirectToPage();
    }
}