// See https://aka.ms/new-console-template for more information

var bankTransactions = GetTransactions("bank.csv");
var ledgerTransactions = GetTransactions("ledger.csv");





#region Helper and models

/// <summary>
/// This method takes a file path as input and reads transaction data from a CSV file.
/// </summary>
static List<TransactionModel> GetTransactions(string filePath)
{
	var lines = File.ReadAllLines(filePath);
	
	return lines.Skip(1) //Skip header
				.Where(line => !string.IsNullOrEmpty(line)) // ignore empty lines
				.Select(line =>
				{
					var parts = line.Split(',');
					return new TransactionModel
					{
						TransactionId = parts[0],
						Date = DateTime.Parse(parts[1]),
						Amount = decimal.Parse(parts[2]),
						Description = parts[3]
					};
				})
				.ToList();
}

/// <summary>
/// This models the transactions we have in the supplied text files.
/// </summary>
internal class TransactionModel
{
	public string TransactionId { get; init; } = default!;
	public DateTime Date { get; init; }
	public decimal Amount { get; init; }
	public string Description { get; init; } = default!;
}

#endregion