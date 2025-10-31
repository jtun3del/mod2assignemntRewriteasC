namespace assignement2;

public class HrPerson
{
    private List<Employee> _employees = new List<Employee>();

    public HrPerson() {

    }

    public void HireEmployee(String firstName, String lastName, String ssn) {
        Employee e = new Employee(firstName, lastName, ssn);
        _employees.Append(e);
        OrientEmployee(e);
    }

    // HRManager delegates work to employee
    private void OrientEmployee(Employee emp) {
        emp.DoFirstTimeOrientation("B101");
    }

    public void OutputReport(string ssn) {

        // find employee in list
        foreach (Employee emp in _employees) {
            if (emp.GetSsn().Equals(ssn)) {
                // if found run report
                if (emp.HasMetWithHr() && emp.HasMetDeptStaff()
                                       && emp.HasReviewedDeptPolicies() && emp.HasMovedIn()) {
                    emp.PrintReport();
                }
                break;
            }
        }
    }
}