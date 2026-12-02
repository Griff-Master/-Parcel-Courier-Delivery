
Imports System
Imports MySql.Data.MySqlClient

Public NotInheritable Class DatabaseConnection

    Private Sub New()
    End Sub

    Public Shared Function GetConnection() As MySqlConnection

        ' Load .env from the application directory or parent directories
        Global.dotenv.net.DotEnv.Load(
            options:=New Global.dotenv.net.DotEnvOptions(
                ignoreExceptions:=False,
                probeForEnv:=True,
                probeLevelsToSearch:=4))

        ' Read database configuration
        Dim host As String =
            Environment.GetEnvironmentVariable("DB_HOST")?.Trim()

        Dim portText As String =
            Environment.GetEnvironmentVariable("DB_PORT")?.Trim()

        Dim databaseName As String =
            Environment.GetEnvironmentVariable("DB_NAME")?.Trim()

        Dim username As String =
            Environment.GetEnvironmentVariable("DB_USER")?.Trim()

        Dim password As String =
            Environment.GetEnvironmentVariable("DB_PASS")

        ' Validate configuration
        If String.IsNullOrWhiteSpace(host) OrElse
           String.IsNullOrWhiteSpace(portText) OrElse
           String.IsNullOrWhiteSpace(databaseName) OrElse
           String.IsNullOrWhiteSpace(username) OrElse
           password Is Nothing Then

            Throw New InvalidOperationException(
                "Database configuration is incomplete. Check your .env file.")
        End If

        ' Validate port
        Dim port As UInteger

        If Not UInteger.TryParse(portText, port) OrElse port = 0 Then
            Throw New InvalidOperationException(
                "The database port configured in .env is invalid.")
        End If

        ' Build MySQL connection string
        Dim builder As New MySqlConnectionStringBuilder With {
            .Server = host,
            .Port = port,
            .Database = databaseName,
            .UserID = username,
            .Password = password
        }

        Return New MySqlConnection(builder.ConnectionString)

    End Function

End Class
