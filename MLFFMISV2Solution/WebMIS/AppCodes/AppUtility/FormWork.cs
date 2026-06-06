public static class FormWork
{
    public static string RecordFetchErrorUI(string message = "Server Error")
    {
        return $"<div class=\"alert alert-danger\"><h3>Error! <span class=\"text-danger fs-5 ms-2\">{message}</span></h3></div>";
    }

    public static string SomethingWentWrong(string message = "Something went wrong")
    {
        return $"<div class='alert alert-danger alert-top-border alert-dismissible fade show' role='alert'>" +
            $"<i class='mdi mdi-block-helper me-3 align-middle text-danger'></i><strong>Error</strong> - {message}</div>";
    }


    public static string NoRecordFoundUI(string message = "No Record Found")
    {
        return $"<div class='alert alert-info alert-top-border alert-dismissible fade show' role='alert'>" +
            $"<i class='mdi mdi-block-helper me-3 align-middle text-info'></i><strong>No-Record</strong> - {message}</div>";
    }
}