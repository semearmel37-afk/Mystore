using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace MyStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OffersController : ControllerBase
    {
        private readonly string _connectionString;

        // Le constructeur récupère l'adresse de la base de données
        public OffersController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // 1. ROUTE GET : Récupérer toutes les offres de stage
        [HttpGet]
        public IActionResult GetOffers()
        {
            List<InternshipOffer> listOffers = new List<InternshipOffer>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM internship_offers ORDER BY posted_at DESC";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                InternshipOffer offer = new InternshipOffer();
                                offer.Id = reader.GetInt32(0);
                                offer.CompanyName = reader.GetString(1);
                                offer.Title = reader.GetString(2);
                                offer.Description = reader.GetString(3);
                                offer.Location = reader.GetString(4);
                                offer.DurationMonths = reader.GetInt32(5);
                                offer.PostedAt = reader.GetDateTime(6);

                                listOffers.Add(offer);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Erreur SQL : " + ex.Message);
            }

            return Ok(listOffers);
        }

        // 1.5 ROUTE GET par ID : Récupérer une seule offre précise (AJOUTÉ ICI 🚀)
        [HttpGet("{id}")]
        public IActionResult GetOfferById(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM internship_offers WHERE id = @id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                InternshipOffer offer = new InternshipOffer();
                                offer.Id = reader.GetInt32(0);
                                offer.CompanyName = reader.GetString(1);
                                offer.Title = reader.GetString(2);
                                offer.Description = reader.GetString(3);
                                offer.Location = reader.GetString(4);
                                offer.DurationMonths = reader.GetInt32(5);
                                offer.PostedAt = reader.GetDateTime(6);

                                return Ok(offer);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Erreur SQL : " + ex.Message);
            }

            return NotFound("Aucune offre de stage trouvée avec cet ID.");
        }

        // 2. ROUTE POST : Ajouter une nouvelle offre de stage
        [HttpPost]
        public IActionResult CreateOffer(InternshipOffer newOffer)
        {
            if (string.IsNullOrEmpty(newOffer.CompanyName) || string.IsNullOrEmpty(newOffer.Title))
            {
                return BadRequest("Le nom de l'entreprise et le titre du poste sont obligatoires !");
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO internship_offers (company_name, title, description, location, duration_months) " +
                                 "VALUES (@company, @title, @desc, @loc, @duration)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@company", newOffer.CompanyName);
                        command.Parameters.AddWithValue("@title", newOffer.Title);
                        command.Parameters.AddWithValue("@desc", newOffer.Description);
                        command.Parameters.AddWithValue("@loc", newOffer.Location);
                        command.Parameters.AddWithValue("@duration", newOffer.DurationMonths);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Erreur lors de la création de l'offre : " + ex.Message);
            }

            return Ok("Offre de stage publiée avec succès !");
        }
    }
}
