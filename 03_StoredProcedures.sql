CREATE PROCEDURE usp_RunPayroll
(
    @Month INT,
    @Year INT
)
AS
BEGIN

    SET NOCOUNT ON;

    BEGIN TRY

        BEGIN TRANSACTION;

        -- Check Duplicate Payroll Run
        
        IF EXISTS
        (
            SELECT 1
            FROM PayrollRuns
            WHERE [Month] = @Month
            AND [Year] = @Year
        )
        BEGIN

            RAISERROR
            (
                'Payroll already exists for selected month and year.',
                16,
                1
            );

            ROLLBACK TRANSACTION;
            RETURN;
        END

    
        -- Create Payroll Run
        
        INSERT INTO PayrollRuns
        (
            [Month],
            [Year]
        )
        VALUES
        (
            @Month,
            @Year
        );

        DECLARE @PayrollRunId INT;

        SET @PayrollRunId = SCOPE_IDENTITY();

       
        -- Generate Payroll Details
      

        INSERT INTO PayrollDetails
        (
            PayrollRunId,
            EmployeeId,
            BasicSalary,
            WorkingDays,
            DaysPresent,
            GrossPay,
            PFDeduction,
            ProfessionalTax,
            NetPay
        )
        SELECT
            @PayrollRunId,
            E.EmployeeId,
            E.BasicSalary,
            A.WorkingDays,
            A.DaysPresent,

            ROUND(
                (E.BasicSalary * 1.0 / A.WorkingDays)
                * A.DaysPresent,
                2
            ) AS GrossPay,

            ROUND(
                E.BasicSalary * 0.12,
                2
            ) AS PFDeduction,

            200 AS ProfessionalTax,

            ROUND(
                (
                    (E.BasicSalary * 1.0 / A.WorkingDays)
                    * A.DaysPresent
                )
                -
                (E.BasicSalary * 0.12)
                -
                200,
                2
            ) AS NetPay

        FROM Employees E
        INNER JOIN Attendance A
            ON E.EmployeeId = A.EmployeeId

        WHERE
            A.[Month] = @Month
            AND A.[Year] = @Year
            AND E.IsActive = 1;

        COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH

END
GO

EXEC usp_RunPayroll 6, 2026;

SELECT * FROM PayrollRuns;
SELECT * FROM PayrollDetails;