using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp5.Model;
using PautaKanbanTp5.Services;

namespace PautaKanbanTp5.Pages;

public class IndexModel : PageModel
{
    public List<EtapaTarefa> Etapas { get; set; } = new();
    private readonly PautaService _pautaService;
    
    public void OnGet()
    {
        Etapas = _pautaService.ListarEtapas();
    }

    public IndexModel(PautaService pautaService)
    {
        _pautaService = pautaService;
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
    
    public List<Model.Tarefa> MontarColuna(EtapaTarefa etapa)
    {
        return _pautaService.MontarColuna(etapa);
    }

    public IActionResult OnPostMover(int id, EtapaTarefa novaEtapa)
    {
        if (!ModelState.IsValid)
        {
            TempData["Mensagem"] = "Etapa inválida.";
            TempData["MensagemTipo"] = "danger";
            return RedirectToPage();
        }

        bool movido = _pautaService.MoverTarefa(id, novaEtapa);

        if (!movido)
        {
            TempData["Mensagem"] = "Tarefa nao existente";
            TempData["MensagemTipo"] = "danger";
        }
        else
        {
            TempData["Mensagem"] = "Tarefa movida para " + _pautaService.GerarNomeEtapaAcentuado(novaEtapa);
            TempData["MensagemTipo"] = "success";
        }
        return RedirectToPage();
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
