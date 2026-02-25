using Microsoft.AspNetCore.Mvc;
using NDD.Data;
using NDD.Models;
using Microsoft.EntityFrameworkCore;

namespace NDD.Controllers
{
    public class DocumentosController : Controller
    {
        private readonly AppDbContext _context;

        public DocumentosController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> IndexDocumentos()
        {
            var documentosTemporarios = await _context.DocumentosTemporarios.ToListAsync();
            var documentosDefinitivos = await _context.DocumentosDefinitivos.ToListAsync();
            {
                var Informacoes = (
                    DocumentosTemporarios: documentosTemporarios.AsEnumerable(),
                    DocumentosDefinitivos: documentosDefinitivos.AsEnumerable()
                    );
                return View(Informacoes);
            }
        }

        public IActionResult CriarDocumentoTemporario() => View();

        [HttpPost]
        public async Task<IActionResult> CriarDocumentoTemporario(Documentos documento)
        {
            if (ModelState.IsValid)
            {
                _context.DocumentosTemporarios.Add((DocumentoTemporario)documento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(IndexDocumentos));
            }
            return View(documento);
        }

        public IActionResult EditarDocumentoTemporario() => View();
        [HttpPost]
        public async Task<IActionResult> EditarDocumentoTemporario(Documentos documento)
        {
            if (ModelState.IsValid)
            {
                _context.DocumentosTemporarios.Update((DocumentoTemporario)documento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(IndexDocumentos));
            }
            return View(documento);
        }
        public IActionResult ExcluirDocumentoTemporario() => View();
        [HttpPost]
        public async Task<IActionResult> ExcluirDocumentoTemporario(int id)
        {
            var documento = await _context.DocumentosTemporarios.FindAsync(id);
            if (documento != null)
            {
                _context.DocumentosTemporarios.Remove(documento);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(IndexDocumentos));
        }

        public IActionResult DeletarDocumento() => View();
        [HttpPost]

        public async Task<IActionResult> DeletarDocumento(int id)
        {
            var documentoTemporario = await _context.DocumentosTemporarios.FindAsync(id);
            if (documentoTemporario != null)
            {
                _context.DocumentosTemporarios.Remove(documentoTemporario);
                await _context.SaveChangesAsync();
            }
            var documentoDefinitivo = await _context.DocumentosDefinitivos.FindAsync(id);
            if (documentoDefinitivo != null)
            {
                _context.DocumentosDefinitivos.Remove(documentoDefinitivo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(IndexDocumentos));
        }


        public IActionResult CriarDocumentoDefinitivo() => View();
        [HttpPost]

        public async Task<IActionResult> CriarDocumentoDefinitivo(Documentos documento)
        {
            if (ModelState.IsValid)
            {
                _context.DocumentosDefinitivos.Add((DocumentoDefinitivo)documento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(IndexDocumentos));
            }
            return View(documento);
        }

        public IActionResult EditarDocumentoDefinitivo() => View();
        [HttpPost]

        public async Task<IActionResult> EditarDocumentoDefinitivo(Documentos documento)
        {
            if (ModelState.IsValid)
            {
                _context.DocumentosDefinitivos.Update((DocumentoDefinitivo)documento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(IndexDocumentos));
            }
            return View(documento);
        }

        public IActionResult ExcluirDocumentoDefinitivo() => View();
        [HttpPost]

        public async Task<IActionResult> ExcluirDocumentoDefinitivo(int id)
        {
            var documento = await _context.DocumentosDefinitivos.FindAsync(id);
            if (documento != null)
            {
                _context.DocumentosDefinitivos.Remove(documento);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(IndexDocumentos));
        }
    }
}
