namespace assignement2;

public class Employee {

    // Use constants for numbers or Strings that are repeated
    // (all are called 'magic numbers', which are evil). This makes editing
    // these values easier -- one place to do it.
    private  string _requiredMsg = " is mandatory ";
    private string _newline = "\n";

    private string _firstName;
    private string _lastName;
    private string _ssn;
    private bool _metWithHr;
    private bool _metDeptStaff;
    private bool _reviewedDeptPolicies;
    private bool _movedIn;
    private string _cubeId;
    private DateTime _orientationDate;
    private EmployeeReportService _reportService = new EmployeeReportService();
    

    /*
        Notice we force certain mandatory properties by using a custom
        constructor. But we use the setter method to perform validation.
     */
    public Employee(string firstName, string lastName, string ssn) {
        // Using setter method guarantees validation will be performed
        // Ignore the warning messages for now. Will be explained later
        Set_firstName(firstName);
        SetLastName(lastName);
        SetSsn(ssn);
    }

    /*
        This should be private because it is useful only to this class and then,
        only as a helper method to other methods. This is method hiding - a type
        of encapsulation where we put frequently used code in one place for easy
        reuse and editing.
     */
    private string GetFormattedDate() {
        return (_orientationDate.ToString("d"));
    }

    /*
        This method is public because it must be available to other classes in
        this project. Notice that it controls the order in which the helper methods
        are called. Order isn't always an issue, but here it obviously is, which
        may be an important requirement.
     */
    public void DoFirstTimeOrientation(string cubeId) {
        _orientationDate = DateTime.Now;
        MeetWithHrForBenefitAndSalaryInfo();
        MeetDepartmentStaff();
        ReviewDeptPolicies();
        MoveIntoCubicle(cubeId);
    }

    // The following methods may be public or private, depending on whether
    // they need to be called from other classes independently.
    //
    // Assume this must be performed first, and assume that an employee
    // would only do this once, upon being hired. If that were true, this
    // method should not be public. It should only be available to this class
    // and should only be called as part of the larger task of:
    // DoFirstTimeOrientation()
    private void MeetWithHrForBenefitAndSalaryInfo() {
        _metWithHr = true;
        _reportService.AddData(_firstName + " " + _lastName + " met with HR on "
                + GetFormattedDate() + _newline);
    }

    // Assume this must be performed second, and assume that an employee
    // would only do this once, upon being hired. If that were true, this
    // method should not be public. It should only be available to this class
    // and should only be called as part of the larger task of:
    // DoFirstTimeOrientation()
    private void MeetDepartmentStaff() {
        _metDeptStaff = true;
        _reportService.AddData(_firstName + " " + _lastName + " met with dept staff on "
                + GetFormattedDate() + _newline);
    }

    // Assume this must be performed third. And assume that because department
    // policies may change that this method may need to be called
    // independently from other classes.
    public void ReviewDeptPolicies() {
        _reviewedDeptPolicies = true;
        _reportService.AddData(_firstName + " " + _lastName + " reviewed dept policies on "
                + GetFormattedDate() + _newline);
    }

    // Assume this must be performed 4th. And assume that because employees
    // sometimes change office locations that this method may need to be called
    // independently from other classes.
    public void MoveIntoCubicle(string cubeId) {
        this._cubeId = cubeId;
        this._movedIn = true;
        _reportService.AddData(_firstName + " " + _lastName + " moved into cubicle "
                + _cubeId + " on " + GetFormattedDate() + _newline);
    }

    public string get_firstName() {
        return _firstName;
    }

    // Setter methods give the developer the power to control what data is
    // allowed through validation. Throwing ane exception is the best
    // practice when validation fails. Don't do a System.out.println()
    // to display an error message -- not the job of this class!
    public void Set_firstName(string firstName) {
        if (firstName == null || String.IsNullOrEmpty(firstName)) {
            throw new ArgumentException("first name" + _requiredMsg);
        }
        this._firstName = firstName;
    }

    public string GetLastName() {
        return _lastName;
    }

    public void SetLastName(string lastName) {
        if (lastName == null || String.IsNullOrEmpty(lastName)) {
            throw new ArgumentException("last name" + _requiredMsg);
        }
        this._lastName = lastName;
    }

    public string GetSsn() {
        return _ssn;
    }

    public void SetSsn(string ssn) {
        if (ssn == null || ssn.Length < 9 || ssn.Length > 11) {
            throw new ArgumentException("ssn" + _requiredMsg
                    + "and must be between 9 and 11 characters (if hyphens are used)");
        }
        this._ssn = ssn;
    }

    public bool HasMetWithHr() {
        return _metWithHr;
    }

    public bool HasMetDeptStaff() {
        return _metDeptStaff;
    }

    public bool HasReviewedDeptPolicies() {
        return _reviewedDeptPolicies;
    }

    public bool HasMovedIn() {
        return _movedIn;
    }

    public string GetCubeId() {
        return _cubeId;
    }

    public void SetCubeId(string cubeId) {
        if (cubeId == null || String.IsNullOrEmpty(cubeId)) {
            throw new ArgumentException("cube id" + _requiredMsg);
        }
        this._cubeId = cubeId;
    }

    public DateTime GetOrientationDate() {
        return _orientationDate;
    }

   

    public void PrintReport() {
        _reportService.OutputReport();
    }
}
