
const apiBaseUrl = "https://localhost:7020/api";

$("#btnRunPayroll").click(async function () {

    const month = $("#month").val();
    const year = $("#year").val();

    const response = await fetch(
        `${apiBaseUrl}/payroll/run`,
        {
            method: "POST",
            headers:
            {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                month: parseInt(month),
                year: parseInt(year)
            })
        });

    const result = await response.json();

    if (!response.ok) {
        showError(result.message);
        return;
    }

    showSuccess(result.message);

    loadPayroll(month, year);
});

$("#btnRunPayroll").click(async function () {

    const month = $("#month").val();
    const year = $("#year").val();

    const response = await fetch(
        `${apiBaseUrl}/payroll/run`,
        {
            method: "POST",
            headers:
            {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                month: parseInt(month),
                year: parseInt(year)
            })
        });

    const result = await response.json();

    if (!response.ok) {
        showError(result.message);
        return;
    }

    showSuccess(result.message);

    loadPayroll(month, year);
});



async function loadPayroll(month, year) {
    const response =
        await fetch(
            `${apiBaseUrl}/payroll/${month}/${year}`);

    const tbody =
        document.getElementById("tblPayroll");

    tbody.innerHTML = "";

    if (!response.ok) {
        document.getElementById("message").innerHTML =
            `
            <div class="alert alert-warning">
                No payroll found for selected month.
            </div>
        `;

        return;
    }

    const payrollData =
        await response.json();

    document.getElementById("message").innerHTML = "";

    let totalNetPay = 0;

    payrollData.forEach(item => {
        totalNetPay += item.netPay;

    tbody.innerHTML += `
  <tr>
    <td>${item.employeeName}</td>
    <td>${item.basicSalary}</td>
    <td>${item.daysPresent}</td>
    <td>${item.grossPay}</td>
    <td>${item.pfDeduction}</td>
    <td>${item.professionalTax}</td>
    <td>${item.netPay}</td>
    <td>
        <button
            class="btn btn-sm btn-info"
            onclick="viewPayslip(${item.payrollRunId}, ${item.employeeId})">
            Payslip
        </button>
    </td>
  </tr>`;
    });

    document.getElementById("totalEmployees")
        .innerText = payrollData.length;

    document.getElementById("totalNetPayroll")
        .innerText = totalNetPay.toFixed(2);
}


function showSuccess(message) {
    $("#message").html(
        `<div class="alert alert-success">${message}</div>`);
}

function showError(message) {
    $("#message").html(
        `<div class="alert alert-danger">${message}</div>`);
}


async function viewPayroll() {
    const month =
        document.getElementById("month").value;

    const year =
        document.getElementById("year").value;

    await loadPayroll(month, year);
}


async function viewPayslip(
    runId,
    employeeId) {
    const response =
        await fetch(
            `${apiBaseUrl}/payroll/${runId}/slip/${employeeId}`);

    if (!response.ok) {
        showError("Payslip not found");
        return;
    }

    const data =
        await response.json();

    document.getElementById("payslipContent")
        .innerHTML = `
        <p><strong>Employee:</strong> ${data.employeeName}</p>
        <p><strong>Basic Salary:</strong> ${data.basicSalary}</p>
        <p><strong>Working Days:</strong> ${data.workingDays}</p>
        <p><strong>Days Present:</strong> ${data.daysPresent}</p>
        <p><strong>Gross Pay:</strong> ${data.grossPay}</p>
        <p><strong>PF:</strong> ${data.pfDeduction}</p>
        <p><strong>Professional Tax:</strong> ${data.professionalTax}</p>
        <p><strong>Net Pay:</strong> ${data.netPay}</p>
        <button
            class="btn btn-primary"
            onclick="window.print()">
            Print Payslip
        </button>
    `;

    new bootstrap.Modal(
        document.getElementById("payslipModal"))
        .show();
}