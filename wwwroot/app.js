const API = "https://localhost:7149/api";

// USERS

async function loadUsers() {

    const response = await fetch(`${API}/User`);

    const users = await response.json();

    let html = "";

    users.forEach(u => {

        html += `
        <tr>
            <td>${u.userId}</td>
            <td>${u.userName}</td>
            <td>${u.email}</td>

            <td>
                <a href="user-detail.html?id=${u.userId}">
                    View
                </a>
            </td>
        </tr>`;
    });

    document.getElementById("userTableBody").innerHTML = html;
}

async function addUser(e) {

    e.preventDefault();

    let user = {
        userName: document.getElementById("userName").value,
        email: document.getElementById("email").value
    };

    const response = await fetch(`${API}/User`, {

        method: "POST",

        headers: {
            "Content-Type": "application/json"
        },

        body: JSON.stringify(user)
    });

    if (response.ok) {
        alert("User Added");
        loadUsers();
    }
}

// TASKS

async function loadTasks() {

    const response = await fetch(`${API}/Task`);

    const tasks = await response.json();

    let html = "";

    tasks.forEach(t => {

        html += `
        <tr>
            <td>${t.title}</td>
            <td>${t.description}</td>
            <td>${t.status}</td>
            <td>${t.userName}</td>

            <td>
                <button onclick="deleteTask(${t.taskId})">
                    Delete
                </button>
            </td>
        </tr>`;
    });

    document.getElementById("taskTableBody").innerHTML = html;
}

async function addTask(e) {

    e.preventDefault();

    let task = {

        title: document.getElementById("title").value,

        description:
            document.getElementById("description").value,

        status:
            document.getElementById("status").value,

        userId:
            parseInt(document.getElementById("userId").value)
    };

    const response = await fetch(`${API}/Task`, {

        method: "POST",

        headers: {
            "Content-Type": "application/json"
        },

        body: JSON.stringify(task)
    });

    if (response.ok) {
        alert("Task Added");
        window.location = "tasks.html";
    }
}

async function deleteTask(id) {

    if (!confirm("Delete task?"))
        return;

    await fetch(`${API}/Task/${id}`, {
        method: "DELETE"
    });

    loadTasks();
}

async function searchTasks() {

    let keyword =
        document.getElementById("search").value;

    if (keyword === "") {
        loadTasks();
        return;
    }

    const response =
        await fetch(`${API}/Task/search?name=${keyword}`);

    const tasks = await response.json();

    let html = "";

    tasks.forEach(t => {

        html += `
        <tr>
            <td>${t.title}</td>
            <td>${t.description}</td>
            <td>${t.status}</td>
            <td>${t.userName}</td>

            <td>
                <button onclick="deleteTask(${t.taskId})">
                    Delete
                </button>
            </td>
        </tr>`;
    });

    document.getElementById("taskTableBody").innerHTML = html;
}

async function populateUserDropdown() {

    const response =
        await fetch(`${API}/User`);

    const users = await response.json();

    let html = "";

    users.forEach(u => {

        html += `
        <option value="${u.userId}">
            ${u.userName}
        </option>`;
    });

    document.getElementById("userId").innerHTML = html;
}
function loadDashboard() {

    alert("Dashboard function called");


    const response = await fetch(`${API}/Task`);

    const data = await response.json();

    let total = data.length;
    let todo = 0;
    let progress = 0;
    let done = 0;

    for (let i = 0; i < data.length; i++) {

        if (data[i].status == "Todo") {
            todo++;
        }
        else if (data[i].status == "In Progress") {
            progress++;
        }
        else if (data[i].status == "Done") {
            done++;
        }
    }

    document.getElementById("totalTasks").innerHTML = total;
    document.getElementById("todoTasks").innerHTML = todo;
    document.getElementById("progressTasks").innerHTML = progress;
    document.getElementById("doneTasks").innerHTML = done;
}