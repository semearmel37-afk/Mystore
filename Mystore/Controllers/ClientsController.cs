using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace MyStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly string _connectionString;

        // Le constructeur va chercher la chaîne de connexion dans appsettings.json
        public ClientsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // Cette route permet de récupérer TOUS les clients (Le "R" du CRUD : Read)
        [HttpGet]
        public IActionResult GetClients()
        {
            List<Client> listClients = new List<Client>();

            try
            {
                // 1. On ouvre le câble de communication avec la base de données
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // 2. On écrit la requête SQL pour demander les clients
                    string sql = "SELECT * FROM clients";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        // 3. On exécute la requête et on lit les lignes une par une
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Client client = new Client();
                                client.Id = reader.GetInt32(0);
                                client.Name = reader.GetString(1);
                                client.Email = reader.GetString(2);
                                // On gère le téléphone et l'adresse qui peuvent être vides (Null)
                                client.Phone = reader.IsDBNull(3) ? null : reader.GetString(3);
                                client.Address = reader.IsDBNull(4) ? null : reader.GetString(4);
                                client.CreatedAt = reader.GetDateTime(5);

                                // On ajoute le client à notre liste
                                listClients.Add(client);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Si une erreur SQL arrive, on la renvoie pour comprendre le problème
                return BadRequest("Erreur de base de données : " + ex.Message);
            }

            // 4. On renvoie la liste complète des clients en texte brut (JSON) au navigateur
            return Ok(listClients);
        } // 👈 Cette accolade ferme UNIQUEMENT la fonction GetClients, le contrôleur reste ouvert !

        // Cette route permet de CRÉER un nouveau client (Le "C" du CRUD : Create)
        [HttpPost]
        public IActionResult CreateClient(Client newClient)
        {
            // Sécurité : On vérifie si l'utilisateur a bien rempli le nom et l'email
            if (string.IsNullOrEmpty(newClient.Name) || string.IsNullOrEmpty(newClient.Email))
            {
                return BadRequest("Le nom et l'email sont obligatoires !");
            }

            try
            {
                // 1. On ouvre le câble de communication
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // 2. On écrit la requête SQL d'insertion
                    string sql = "INSERT INTO clients (name, email, phone, address) " +
                                 "VALUES (@name, @email, @phone, @address)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        // 3. On remplace les @paramètres par les vraies valeurs envoyées par le navigateur
                        command.Parameters.AddWithValue("@name", newClient.Name);
                        command.Parameters.AddWithValue("@email", newClient.Email);

                        // Si le téléphone ou l'adresse sont vides, on envoie la valeur NULL de SQL
                        command.Parameters.AddWithValue("@phone", newClient.Phone ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@address", newClient.Address ?? (object)DBNull.Value);

                        // 4. On exécute l'ordre de création dans la base de données
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Si l'email existe déjà (contrainte UNIQUE) ou autre bug SQL
                return BadRequest("Erreur lors de la création : " + ex.Message);
            }

            // 5. Tout s'est bien passé ! On renvoie un message de succès
            return Ok("Client créé avec succès !");
        } // 👈 Cette accolade ferme la fonction CreateClient
    } // 👈 Cette accolade ferme la classe ClientsController
} // 👈 Cette accolade ferme le namespace
