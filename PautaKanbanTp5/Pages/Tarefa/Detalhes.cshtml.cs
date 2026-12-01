using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp5.Model;
using PautaKanbanTp5.Services;

namespace PautaKanbanTp5.Pages.Tarefa;

public class DetalhesModel : PageModel
{
    public Model.Tarefa? Tarefa { get; set; }
    private readonly PautaService _pautaService;

    public DetalhesModel(PautaService pautaService)
    {
        _pautaService = pautaService;
    }
    
    public IActionResult OnGet(int id)
    {
        Tarefa = _pautaService.BuscarTarefa(id);
        if (Tarefa == null)
        {
            return RedirectToPage("/Index");
        }
        return Page();
    }
    
    public string GerarNomeEtapa(EtapaTarefa etapa)
    {
        return _pautaService.GerarNomeEtapaAcentuado(etapa);
    }
    
    public string GerarNomePrioridade(PrioridadeTarefa prioridade)
    {
        return _pautaService.GerarNomePrioridadeAcentuado(prioridade);
    }

    public string GerarCorPrioridade(PrioridadeTarefa prioridade)
    {
        return _pautaService.GerarCorPrioridade(prioridade);
    }

    public IActionResult OnPostExcluir(int id)
    {
        bool excluido = _pautaService.ExcluirTarefa(id);

        if (!excluido)
        {
            TempData["Mensagem"] = "Tarefa não encontrada.";
            TempData["MensagemTipo"] = "danger";
        }
        else
        {
            TempData["Mensagem"] = "Tarefa excluída.";
            TempData["MensagemTipo"] = "success";
        }

        return RedirectToPage("/Index");
    }
}