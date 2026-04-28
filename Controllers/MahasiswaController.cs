using Aurel_Adestira_Salsabila_tpmodul9_103082400041.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aurel_Adestira_Salsabila_tpmodul9_103082400041.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MahasiswaController : ControllerBase
    {
        private static List<Mahasiswa> _mahasiswaList = new List<Mahasiswa>
        {
            new Mahasiswa("Aurel", "1302200001"),
            new Mahasiswa("Ades", "1302200002"),
            new Mahasiswa("Tira", "1302200003")
        };

        [HttpGet]
        public ActionResult<List<Mahasiswa>> GetAll()
        {
            return Ok(_mahasiswaList);
        }

        [HttpGet("{id}")]
        public ActionResult<Mahasiswa> GetByIndex(int id)
        {
            if (id < 0 || id >= _mahasiswaList.Count)
            {
                return NotFound($"Mahasiswa dengan index {id} tidak ditemukan.");
            }
            return Ok(_mahasiswaList[id]);
        }

        [HttpPost]
        public ActionResult<Mahasiswa> Add([FromBody] Mahasiswa mahasiswa)
        {
            _mahasiswaList.Add(mahasiswa);
            return Ok(mahasiswa);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (id < 0 || id >= _mahasiswaList.Count)
            {
                return NotFound($"Mahasiswa dengan index {id} tidak ditemukan.");
            }

            _mahasiswaList.RemoveAt(id);
            return Ok($"Mahasiswa dengan index {id} berhasil dihapus.");
        }
    }
}
