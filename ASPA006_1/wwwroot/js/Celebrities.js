
const container = document.querySelector(".photosContainer");

async function loadCelebrities() {
    const response = await fetch("https://localhost:7245/api/Celebrities");
    const celebrities = await response.json();
    console.log(celebrities);

    celebrities.forEach(c => {
        const img = document.createElement("img");
        img.src = `/api/Celebrities/photo/${c.reqPhotoPath}`; 
        img.height = 200;

        img.onclick = async () => {
            const infoContainer = document.createElement("div");
            infoContainer.classList.add("infoContainer");

            const eventsResponse = await fetch(`/api/Lifeevents/Celebrities/${c.id}`);
            const events = await eventsResponse.json();

            const eventsArray = Array.isArray(events) ? events : [events];

            const eventsText = eventsArray
                .map(e => `${e.date} — ${e.description}`)
                .join("\n");

            infoContainer.innerText = `${c.fullName}\n\n${eventsText}`;

            document.body.append(infoContainer);
        };

        container.appendChild(img);
    });
}

loadCelebrities();


