function load_department(branchId, routes) {
    $.ajax({
        url: routes.departmentByBranch,
        type: "POST",
        headers: { 'X-CSRF-Token': routes.csrfToken },
        data: { branch_id: branchId },
        success: function(data) {
            $.each(data.departments, function(key, department) {
                $('#department_id').append('<option value="' + department.id + '">' + department.name + '</option>');
            });
        },
        error: function(xhr) {
            let msg = xhr.responseJSON?.message || 'Failed to load departments!';
            warningMsg(msg);
        }
    });
}

function load_designation(departmentId, routes) {
    $.ajax({
        url: routes.designationByDepartment,
        type: "POST",
        headers: { 'X-CSRF-Token': routes.csrfToken },
        data: { department_id: departmentId },
        success: function(data) {
            $.each(data.designations, function(key, designation) {
                $('#designation_id').append('<option value="' + designation.id + '">' + designation.name + '</option>');
            });
        },
        error: function(xhr) {
            let msg = xhr.responseJSON?.message || 'Failed to load designations!';
            warningMsg(msg);
        }
    });
}
