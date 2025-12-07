function getAllUsers() {
    $.ajax({
        url: "/Home/GetAllUsers",
        method: "GET",
        success: (data) => {
            let content = "";
            for (let i = 0; i < data.length; i++) {
                let style = '';

                // following user logic :
                let subContent = "";
                if (data[i].hasRequestPending) {
                    subContent = `<button class='btn btn-secondary' onclick="takeRequest(${data[i].id})">Already Sent</button>`;
                } else {
                    if (data[i].isFriend) {
                        subContent = `<button class='btn btn-secondary'>UnFollow</button>`;
                    } else {
                        subContent = `<button onclick="sendFollow('${data[i].id}')" class='btn btn-primary'>Follow</button>`
                    }
                }

                //
                if (data[i].isOnline) style = "border:5px solid springgreen;";
                else style = "border:5px solid red;";
                let item = `
                <div class='card' style='${style}width=220px;margin:5px;'>
                    <img style='width:100%;height:220px' src='/images/${data[i].imageUrl}'/>
                    <div class='card-body'>
                        <h5 class='card-title'>${data[i].userName}</h5>
                        <p class='card-text'>${data[i].email}</p>
                        ${subContent}
                    </div>
                </div>
                `;
                content += item;
            }
            $("#allusers").html(content);
        }
    })
}

getAllUsers();
getMyRequests();

function sendFollow(id) {
    const element = document.querySelector("#alert");
    element.style.display = "none";
    $.ajax({
        url: `/Home/SendFollow/${id}`,
        method: "GET",
        success: (data) => {
            element.style.display = "block";
            element.textContent = "Your friend request sent succesfully !";
            sendFollowCall(id);
            getAllUsers();
            setTimeout(() => {
                element.innerHTML = "";
                element.style.display = "none";
            }, 5000);       
        }
    });
}

function getMyRequests() {
    $.ajax({
        url: "/Home/GetAllRequests",
        method: "GET",
        success: (data) => {
            $("#requests").html("");
            let content = "";
            let subcontent = "";

            for (let i = 0; i < data.length; i++) {
                if (data[i].status == "Request") {
                    subcontent = `
                    <div class='card-body'>
                        <button class='btn btn-success' onclick="acceptRequest('${data[i].senderId}','${data[i].receiverId}',${data[i].id})">Accept</button>
                        <button class='btn btn-secondary' onclick="declineRequest(${data[i].id},'${data[i].senderId}')">Decline</button>
                    </div>
                    `;
                } else {
                    subcontent = `
                    <button class='btn btn-warning' onclick="deleteRequest(${data[i].Id})">Remove</button>
                    `;
                }
                let item = `
                <div class='card' style='width:15rem;'>
                    <div class='card-body'>
                        <h5>Request</h5>
                        <ul class='list-group list-group-flush'>
                            <li>${data[i].content}</li>
                        </ul>
                        ${subcontent}
                    </div>
                </div>`;

                content += item;
            }
            $("#requests").html(content);
        }
    });
}

async function declineRequest(id ,senderId) {
    $.ajax({
        url: `/Home/DeclineRequest?id=${id}&senderId=${senderId}`,
        method: "GET",
        success: (data) => {
            const element = document.querySelector("#alert");
            element.style.display = "block";
            element.textContent = "You declined request .";
            sendFollowCall(senderId);
            getMyRequests();
            getAllUsers();
            setTimeout(() => {
                element.style.display = "none";
                element.textContent = "";
            }, 5000)
        }
    });
}

async function acceptRequest(id, id2, requestId) {
    $.ajax({
        url: `/Home/AcceptRequest?userId=${id}&senderId=${id2}&requestId=${requestId}`,
        method: "GET",
        success: (data) => {
            const element = document.querySelector("#alert");
            element.style.display = "block";
            element.textContent = "You accepted request succesfully .";
            getAllUsers();
            sendFollowCall(id);
            sendFollowCall(id2);
            setTimeout(() => {
                element.style.display = "none";
                element.textContent = "";
            }, 5000)
        }
    });
}

async function deleteRequest(id) {
    $.ajax({
        url: `/Home/DeleteRequest/${id}`,
        method: "DELETE",
        success: (data) => {
            getMyRequests();
        }
    });
}

async function takeRequest(id) {
    $.ajax({
        url: `/Home/TakeRequest?id=${id}`,
        method: "DELETE",
        success: (data) => {
            const element = document.querySelector("#alert");
            element.style.display = "block";
            element.textContent = "You  take your request succesfully .";
            getAllUsers();
            sendFollowCall(id);
            setTimeout(() => {
                element.style.display = "none";
                element.textContent = "";
            }, 5000)
        }
    });
}