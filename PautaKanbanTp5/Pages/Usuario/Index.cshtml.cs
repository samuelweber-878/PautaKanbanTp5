using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp5.Services;

namespace PautaKanbanTp5.Pages.Usuario;
using PautaKanbanTp5.Model;
public class IndexModel : PageModel
{
    private readonly UsuarioService _usuarioService;
    public List<Model.Usuario> Usuarios { get; set; } = new();
    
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