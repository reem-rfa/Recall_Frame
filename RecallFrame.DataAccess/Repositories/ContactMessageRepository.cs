using System.Data;
using Microsoft.Data.SqlClient;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Database;

namespace RecallFrame.DataAccess.Repositories;

// CRUD لجدول dbo.ContactMessages (نموذج Contact Us).
public sealed class ContactMessageRepository : IContactMessageRepository
{
    private static readonly string[] Statuses = { "New", "Resolved" };

    // 1) Insert: حفظ رسالة جديدة وإرجاع رقمها
    public async Task<int> InsertAsync(ContactMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        const string sql = @"
INSERT INTO dbo.ContactMessages
    (FullName, Email, Phone, MessageType, Priority, IssueDate, Subject, Body)
OUTPUT INSERTED.MessageId
VALUES
    (@FullName, @Email, @Phone, @MessageType, @Priority, @IssueDate, @Subject, @Body);";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = message.FullName.Trim();
        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = message.Email.Trim();
        cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = message.Phone.Trim();
        cmd.Parameters.Add("@MessageType", SqlDbType.NVarChar, 30).Value = message.MessageType;
        cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 10).Value = message.Priority;
        cmd.Parameters.Add("@IssueDate", SqlDbType.Date).Value =
            (object?)message.IssueDate?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@Subject", SqlDbType.NVarChar, 150).Value = message.Subject.Trim();
        cmd.Parameters.Add("@Body", SqlDbType.NVarChar, 2000).Value = message.Body.Trim();

        await conn.OpenAsync();
        return (int)(await cmd.ExecuteScalarAsync()
            ?? throw new InvalidOperationException("Saving the message returned no ID."));
    }

    // 2) Select: كل الرسائل، الأحدث أولًا
    public async Task<IReadOnlyList<ContactMessage>> GetAllAsync()
    {
        const string sql = @"
SELECT MessageId, FullName, Email, Phone, MessageType, Priority,
       IssueDate, Subject, Body, Status, CreatedAt
FROM dbo.ContactMessages
ORDER BY CreatedAt DESC, MessageId DESC;";

        var list = new List<ContactMessage>();
        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new ContactMessage
            {
                MessageId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Email = reader.GetString(2),
                Phone = reader.GetString(3),
                MessageType = reader.GetString(4),
                Priority = reader.GetString(5),
                IssueDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                Subject = reader.GetString(7),
                Body = reader.GetString(8),
                Status = reader.GetString(9),
                CreatedAt = reader.GetDateTime(10)
            });
        }
        return list;
    }

    // 3) Update: تغيير حالة الرسالة
    public async Task UpdateStatusAsync(int messageId, string status)
    {
        if (!Statuses.Contains(status))
            throw new ArgumentException("Status must be New or Resolved.", nameof(status));

        const string sql = "UPDATE dbo.ContactMessages SET Status = @Status WHERE MessageId = @Id;";
        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 10).Value = status;
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = messageId;
        await conn.OpenAsync();
        if (await cmd.ExecuteNonQueryAsync() != 1)
            throw new InvalidOperationException($"Message {messageId} was not found.");
    }

    // 4) Delete: حذف رسالة
    public async Task DeleteAsync(int messageId)
    {
        const string sql = "DELETE FROM dbo.ContactMessages WHERE MessageId = @Id;";
        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = messageId;
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}
