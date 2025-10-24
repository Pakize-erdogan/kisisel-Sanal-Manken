document.addEventListener('DOMContentLoaded', () => {
  const chatInput = document.getElementById("chat-input");
  const sendButton = document.getElementById("send-button");
  const chatContainer = document.getElementById("chat-container");

  // Bu alan: iframe yerine model kapsayıcı (div) olabilir
  const modelContainer = document.getElementById("model-placeholder");

  function addMessage(message, isUser) {
    const messageDiv = document.createElement("div");
    messageDiv.className = isUser
      ? "user-message bg-primary text-white rounded-lg p-3 mb-4 ml-auto max-w-[80%]"
      : "bot-message bg-gray-100 rounded-lg p-3 mb-4 max-w-[80%]";
    messageDiv.innerHTML = `<p>${message}</p>`;
    chatContainer.appendChild(messageDiv);
    chatContainer.scrollTop = chatContainer.scrollHeight;
  }

  function handleChatMessage(message) {
    const msg = message.toLowerCase();

    // GITHUB PAGES linklerini buraya yaz
    const blackModelURL = "https://pakize-erdogan.github.io/Black-Dress_model/";
    const whiteModelURL = "https://pakize-erdogan.github.io/kisisel_Sanal_Manken/";

    if (msg.includes("siyah")) {
      modelContainer.innerHTML = `<iframe src="${blackModelURL}" class="w-full h-[500px] border-0 rounded-lg"></iframe>`;
      return "Siyah elbise yüklendi. Harika bir seçim!";
    } else if (msg.includes("beyaz") || msg.includes("açık renk")) {
      modelContainer.innerHTML = `<iframe src="${whiteModelURL}" class="w-full h-[500px] border-0 rounded-lg"></iframe>`;
      return "Beyaz elbise senin için yüklendi. Işıltılı görünmeye hazırsın!";
    } else {
      modelContainer.innerHTML = `<div class="text-center p-6">
        <div class="w-16 h-16 mx-auto mb-4 flex items-center justify-center">
          <i class="ri-t-shirt-line ri-3x text-gray-300"></i>
        </div>
        <p class="text-gray-400">Outfit will appear here</p>
        <p class="text-gray-300 text-sm mt-2">Start a conversation with our Style Assistant</p>
      </div>`;
      return "Tam anlayamadım. Etkinlikten biraz daha bahseder misin?";
    }
  }

  function handleSendMessage() {
    const message = chatInput.value.trim();
    if (message) {
      addMessage(message, true);
      chatInput.value = "";

      setTimeout(() => {
        const response = handleChatMessage(message);
        addMessage(response, false);
      }, 800);
    }
  }

  sendButton.addEventListener("click", handleSendMessage);
  chatInput.addEventListener("keypress", function (e) {
    if (e.key === "Enter") {
      handleSendMessage();
    }
  });
});


