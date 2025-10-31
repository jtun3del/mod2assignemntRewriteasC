namespace assignement2;

public class EmployeeReportService {

    private string _report = "";

    public void AddData(String data) {
        _report += data;
    }

    public void ClearReport() {
        _report = "";
    }

    public void OutputReport() {
        Console.WriteLine(_report);
    }

}
