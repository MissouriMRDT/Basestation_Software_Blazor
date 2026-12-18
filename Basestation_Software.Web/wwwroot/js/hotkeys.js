let keydownHandler;

export function register(dotNetReference) {
    if (keydownHandler) {
        document.removeEventListener("keydown", keydownHandler);
    }

    keydownHandler = event => {
        if (event.isComposing || !(event.target instanceof Element)) {
            return;
        }

        if (event.target.closest('input, textarea, select, [contenteditable]:not([contenteditable="false"]), [role="textbox"], .macros-modal')) {
            return;
        }

        dotNetReference.invokeMethodAsync("HandleDocumentKeyDown", event.key)
            .catch(error => console.error("Failed to process keyboard shortcut.", error));
    };

    document.addEventListener("keydown", keydownHandler);
}

export function dispose() {
    if (keydownHandler) {
        document.removeEventListener("keydown", keydownHandler);
        keydownHandler = undefined;
    }
}
