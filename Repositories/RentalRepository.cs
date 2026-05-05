using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Primitives;
using Test_Example.DTOs;
using Test_Example.Exception;
using static System.Net.WebRequestMethods;

public class RentalRepository : IRentalRepository
{
    private readonly string _connectionString;
    public RentalRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Missing 'Default' connection string.");
    }

    public async Task<CustomerRentalsResponseDTO?> GetCustomerRentalsAsync(int customerId)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string firstName;
        String lastName;

        string sql = "SELECT ...";

        await using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@CustomerId", customerId);

        await using var reader = await command.ExecuteReaderAsync();
        if(!await reader.Read()) {
                return null; 
        }
        firstName = reader.getString(0);
        lastName = reader.getString(1);

        var rentalsById = new Dictionary<int, RentalResponse>();
        //same method, .,,.
        //SELECT  ... FROM x JOIN y  ON y... = x... WHERE r.customer_id = @customerId ORDER BY ...
        while (await reader.ReadAsync())
        {
            var rentalId = reader.GetInt32(0);
            //...
        }
        return new CustomerRentalsResponseDTO
        {
            //...
        };
        
    }

    public async Task<RentalResponseDTO?> GetRentalByIdAsync(int rentalId)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string sql = "SELECT ...";

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }
        return new RentalResponseDTO
        {
            //...
        };
    }

    public async Task CreateRentalAsync(int customerId, CreateRentalRequestDTO request)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            //Insert new row into rental
            string sql = "INSERT INTO ...";
            await using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
            command.Parameters.AddWithValue(//...);
            commnad.Parameters.AddWithValue(//...);
            //etc..
        }
        int rentalId = Convert.ToInt32(await command.ExecuteScalarAsync());
        //Insert each movie into rental items with the new rentalId
        foreach (var movie in request.Movies)
        {
            string moviesql = "SELECT ...";
            await using var getMovieCommand = new SqlCommand(sql, connection, (SqlTransaction)transaction);
            getMovieCommand.Parameters.AddWithValue(//...);
            int MovieId = Convert.ToInt32(await getMovieCommand.ExecuteScalarAsync());

            string itemsql = "INSERT INTO ...";
            await using var insertItemCommand = new SqlCommand(itemsql, connection, (SqlTransaction)transaction);
            insertItemCommand.Parameters.AddWithValue(//...);
            //...
            await insertItemCommand.ExecuteScalarAsync();
        }
        await transaction.CommitAsync();
        catch {
            await transaction.RollbackAsync();

            throw;

        }
    }
    public async Task AddCustomerAsync(CustomerDTO customer)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "INSERT INTO ... VALUES ... ",
            connection);
        command.Parameters.AddWithValue("@firstName", customer.FirstName);
        command.Parameters.AddWithValue("@lastName", customer.LastName);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateRentalAsync(int customerId, int rentalId, CreateRentalRequestDTO request)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            string sql = "UPDATE ... SET ... WHERE ...";
            await using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
            command.Parameters.AddWithValue(//...);
            await command.ExecuteScalarAsync();

            string deleteItemsSql = "DELETE FROM ... WHERE ...";
            await using var deleteCommand = new SqlCommand(deleteItemsSql, connection, (SqlTransaction)transaction);
            deleteCommand.Parameters.AddWithValue(//...);
            await deleteCommand.ExecuteScalarAsync();

            foreach(var movie in request.Movies)
            {
                string moviesql = "SELECT ...";
                await using var getMovieCommand = new SqlCommand(sql, connection, (SqlTransaction)transaction);
                getMovieCommand.Parameters.AddWithValue(//...);
                int MovieId = Convert.ToInt32(await getMovieCommand.ExecuteScalarAsync());
                string itemsql = "INSERT INTO ...";
                await using var insertItemCommand = new SqlCommand(itemsql, connection, (SqlTransaction)transaction);
                insertItemCommand.Parameters.AddWithValue(//...);
                //...
                await insertItemCommand.ExecuteScalarAsync();
            }
            await transaction.CommitAsync();

        }

        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
        //Update rental and rental items
    }

    public async Task DeleteRentalAsync(int customerId, int rentalId)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            string sql = "DELETE FROM ... WHERE ...";
            await using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
            command.Parameters.AddWithValue(//...);
            await command.ExecuteScalarAsync();

            await transaction.CommitAsync();

        }
        catch         
        {
            await transaction.RollbackAsync();
            throw;
        }
        //Delete rental and/or rental items
    }
}