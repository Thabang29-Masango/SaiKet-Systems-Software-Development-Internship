let posts = JSON.parse(localStorage.getItem("posts")) || [];

function addPost() {

    const title =
        document.getElementById("title").value;

    const content =
        document.getElementById("content").value;

    if (title === "" || content === "") {

        alert("Please enter both title and content.");

        return;
    }

    const post = {
        id: Date.now(),
        title: title,
        content: content
    };

    posts.push(post);

    savePosts();

    document.getElementById("title").value = "";
    document.getElementById("content").value = "";

    displayPosts();
}


function savePosts() {

    localStorage.setItem(
        "posts",
        JSON.stringify(posts)
    );
}


function displayPosts() {

    const postList =
        document.getElementById("postList");

    postList.innerHTML = "";

    posts.forEach(function(post) {

        const postElement =
            document.createElement("div");

        postElement.className = "post";

        postElement.innerHTML = `
            <h3>${post.title}</h3>

            <p>${post.content}</p>

            <button
                class="delete-button"
                onclick="deletePost(${post.id})">

                Delete Post

            </button>
        `;

        postList.appendChild(postElement);
    });
}


function deletePost(id) {

    posts = posts.filter(
        function(post) {
            return post.id !== id;
        }
    );

    savePosts();

    displayPosts();
}


displayPosts();