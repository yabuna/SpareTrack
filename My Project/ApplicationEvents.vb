Namespace My
    Partial Friend Class MyApplication

        ''' <summary>Creates the database (first run) before the main form opens.</summary>
        Private Sub MyApplication_Startup(sender As Object, e As Global.Microsoft.VisualBasic.ApplicationServices.StartupEventArgs) Handles Me.Startup
            Try
                Db.EnsureDatabase()
            Catch ex As Exception
                MessageBox.Show("SpareTrack could not open or create its database:" & vbCrLf & vbCrLf & ex.Message & vbCrLf & vbCrLf &
                                "Database file: " & Db.DbFile & vbCrLf & vbCrLf &
                                "If the message mentions 'provider is not registered', install the Microsoft Access Database Engine " &
                                "(ACE OLEDB 12.0 or newer) with the same bitness (32/64-bit) as this app.",
                                "SpareTrack", MessageBoxButtons.OK, MessageBoxIcon.Error)
                e.Cancel = True
            End Try
        End Sub

        Private Sub MyApplication_UnhandledException(sender As Object, e As Global.Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs) Handles Me.UnhandledException
            MessageBox.Show("Unexpected error:" & vbCrLf & e.Exception.Message, "SpareTrack", MessageBoxButtons.OK, MessageBoxIcon.Error)
            e.ExitApplication = False
        End Sub

    End Class
End Namespace
