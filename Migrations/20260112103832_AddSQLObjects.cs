using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HCAMiniProject.Migrations
{
    public partial class AddSQLObjects : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sp = @"
CREATE OR ALTER PROCEDURE [Healthcare].[sp_CreateAppointment]
    @PatientId int,
    @Date datetime2,
    @Reason nvarchar(500),
    @DoctorName nvarchar(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [Healthcare].[Appointment] ([PatientId], [Date], [Reason], [DoctorName])
    VALUES (@PatientId, @Date, @Reason, @DoctorName);
    
    SELECT CAST(SCOPE_IDENTITY() as int);
END";

            var trigger = @"
CREATE OR ALTER TRIGGER [Healthcare].[trg_AuditAppointment]
ON [Healthcare].[Appointment]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Action nvarchar(50);
    DECLARE @Details nvarchar(1000);
    DECLARE @RecordId int;

    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        IF EXISTS (SELECT * FROM deleted) -- Update
        BEGIN
            SET @Action = 'UPDATE';
            SELECT TOP 1 @RecordId = Id FROM inserted;
            SET @Details = 'Updated Appointment for PatientId: ' + CAST((SELECT PatientId FROM inserted) AS NVARCHAR(50));
        END
        ELSE -- Insert
        BEGIN
            SET @Action = 'INSERT';
            SELECT TOP 1 @RecordId = Id FROM inserted;
            SET @Details = 'Created Appointment for PatientId: ' + CAST((SELECT PatientId FROM inserted) AS NVARCHAR(50));
        END
    END
    ELSE -- Delete
    BEGIN
        SET @Action = 'DELETE';
        SELECT TOP 1 @RecordId = Id FROM deleted;
        SET @Details = 'Deleted Appointment Id: ' + CAST((SELECT Id FROM deleted) AS NVARCHAR(50));
    END

    INSERT INTO [Healthcare].[AuditLog] ([Action], [TableName], [RecordId], [Date], [Details])
    VALUES (@Action, 'Appointment', @RecordId, GETDATE(), @Details);
END";

            migrationBuilder.Sql(sp);
            migrationBuilder.Sql(trigger);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE [Healthcare].[sp_CreateAppointment]");
            migrationBuilder.Sql("DROP TRIGGER [Healthcare].[trg_AuditAppointment]");
        }
    }
}
