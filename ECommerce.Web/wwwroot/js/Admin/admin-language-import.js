/* ============================================================
   ADMIN LANGUAGE TRANSLATION
   ------------------------------------------------------------
   Features:
   - One-click automatic batch processing
   - Live translation progress
   - Translation coverage percentage
   - Remaining translation count
   - Stop functionality
   - Provider error handling
   - Preserves successfully saved translations
   - Prevents duplicate submissions in the current page
   ============================================================ */

(() => {
    "use strict";

    const panel = document.getElementById("languageTranslationPanel");

    if (!panel) return;

    const progressBar = document.getElementById("translationProgressBar");
    const progressTrack = document.getElementById("translationProgressTrack");
    const progressTitle = document.getElementById("translationProgressTitle");
    const progressDescription = document.getElementById("translationProgressDescription");

    const translatedCount = document.getElementById("translatedCount");
    const remainingCount = document.getElementById("remainingCount");
    const percentageElement = document.getElementById("translationPercentage");

    const statusMessage = document.getElementById("translationStatusMessage");
    const stopButton = document.getElementById("stopTranslationButton");

    const forms = document.querySelectorAll(".js-translation-form");
    const buttons = document.querySelectorAll(".js-translation-button");

    let isRunning = false;
    let stopRequested = false;

    // ============================================================
    // LOCALIZED MESSAGES
    // ============================================================

    function message(key, fallback) {
        const value = panel.dataset[key];

        return value && value.trim().length > 0
            ? value
            : fallback;
    }

    // ============================================================
    // BUTTON STATE
    // ============================================================

    function setButtonsDisabled(disabled) {
        buttons.forEach(button => {
            button.disabled = disabled;
        });
    }

    // ============================================================
    // UPDATE PROGRESS
    // ============================================================

    function updateProgress(total, remaining) {
        total = Number(total);
        remaining = Number(remaining);

        if (!Number.isFinite(total) || total < 0) total = 0;
        if (!Number.isFinite(remaining) || remaining < 0) remaining = 0;

        remaining = Math.min(total, remaining);

        const completed = total - remaining;

        const percentage = total === 0
            ? 0
            : Math.round((completed / total) * 100);

        translatedCount.textContent = completed.toLocaleString();
        remainingCount.textContent = remaining.toLocaleString();
        percentageElement.textContent = `${percentage}%`;

        progressBar.style.width = `${percentage}%`;
        progressTrack.setAttribute("aria-valuenow", String(percentage));
    }

    // ============================================================
    // DISPLAY STATUS
    // ============================================================

    function showStatus(text, type = "info") {
        statusMessage.textContent = text;

        statusMessage.className =
            `translation-status-message translation-status-${type}`;
    }

    // ============================================================
    // PROVIDER ERROR MAPPING
    // ============================================================

    function getErrorMessage(errorKey) {
        const errors = {
            TranslationProviderUnavailable: message(
                "providerError",
                "Translation provider is temporarily unavailable."
            ),

            TranslationManualReviewRequired: message(
                "reviewError",
                "Some translations require manual review."
            ),

            TranslationImportFailed: message(
                "failed",
                "Translation import failed."
            )
        };

        return errors[errorKey] ||
            message("failed", "Translation could not be completed.");
    }

    // ============================================================
    // BUTTON AND PROGRESS RESET
    // ============================================================

    function startProgress(languageName) {
        panel.hidden = false;

        progressBar.classList.remove("bg-danger", "bg-success");
        progressBar.classList.add("progress-bar-animated");

        progressTitle.textContent =
            `${message("processing", "Translating")} - ${languageName}`;

        progressDescription.textContent =
            message("processing", "Translation in progress");

        updateProgress(0, 0);
        showStatus(
            message("processing", "Translation in progress"),
            "info"
        );

        stopButton.disabled = false;
        stopButton.hidden = false;
    }

    // ============================================================
    // TRANSLATE ALL ELIGIBLE KEYS
    // ============================================================

    async function translateAll(form) {
        if (isRunning) return;

        isRunning = true;
        stopRequested = false;

        setButtonsDisabled(true);

        const languageName =
            form.dataset.languageName || "Language";

        startProgress(languageName);

        const formData = new FormData(form);

        let previousRemaining = null;
        let totalImportedThisRun = 0;
        let completed = false;

        try {
            while (!stopRequested) {

                const response = await fetch(form.action, {
                    method: "POST",
                    body: formData,
                    credentials: "same-origin",
                    headers: {
                        "Accept": "application/json"
                    }
                });

                if (!response.ok) {
                    throw new Error(`HTTP ${response.status}`);
                }

                const contentType =
                    response.headers.get("content-type") || "";

                if (!contentType.includes("application/json")) {
                    throw new Error("Unexpected server response.");
                }

                const result = await response.json();

                const imported = Number(result.imported);
                const remaining = Number(result.remaining);
                const total = Number(result.totalKeys);

                if (
                    !Number.isFinite(imported) ||
                    !Number.isFinite(remaining) ||
                    !Number.isFinite(total) ||
                    imported < 0 ||
                    remaining < 0 ||
                    total < 0 ||
                    remaining > total
                ) {
                    throw new Error("Invalid translation progress.");
                }

                totalImportedThisRun += imported;

                // Update after every server response, including partial failures.
                if (total > 0) {
                    updateProgress(total, remaining);
                }

                const progressText =
                    `${message("remaining", "Remaining")}: ${remaining}`;

                showStatus(
                    `${totalImportedThisRun} imported in this run. ${progressText}`,
                    "info"
                );

                // Stop immediately when provider or validation reports an error.
                if (!result.success || result.errorKey) {
                    progressBar.classList.remove("progress-bar-animated");

                    showStatus(
                        `${getErrorMessage(result.errorKey)} ` +
                        `${totalImportedThisRun} translations saved in this run.`,
                        "error"
                    );

                    break;
                }

                // All keys translated.
                if (remaining === 0) {
                    completed = true;

                    progressBar.classList.remove("progress-bar-animated");
                    progressBar.classList.add("bg-success");

                    progressTitle.textContent =
                        message("completed", "Translation completed");

                    showStatus(
                        message("completed", "Translation completed successfully."),
                        "success"
                    );

                    break;
                }

                // Prevent an infinite loop when the server cannot make progress.
                if (imported === 0 ||
                    (previousRemaining !== null &&
                        remaining >= previousRemaining)) {

                    progressBar.classList.remove("progress-bar-animated");

                    showStatus(
                        message(
                            "reviewError",
                            "Remaining translations need manual review."
                        ),
                        "warning"
                    );

                    break;
                }

                previousRemaining = remaining;

                // Small pause between batches.
                await new Promise(resolve => setTimeout(resolve, 800));
            }

            if (stopRequested && !completed) {
                progressBar.classList.remove("progress-bar-animated");

                showStatus(
                    message("stopped", "Translation stopped."),
                    "warning"
                );
            }

        } catch (error) {
            console.error("Language translation error:", error);

            progressBar.classList.remove("progress-bar-animated");
            progressBar.classList.add("bg-danger");

            showStatus(
                message(
                    "failed",
                    "Translation failed. Saved translations have been preserved."
                ),
                "error"
            );

        } finally {
            isRunning = false;
            stopRequested = false;

            setButtonsDisabled(false);

            stopButton.disabled = true;
            stopButton.hidden = true;
        }
    }

    // ============================================================
    // FORM SUBMISSION
    // ============================================================

    forms.forEach(form => {
        form.addEventListener("submit", event => {
            event.preventDefault();

            if (isRunning) return;

            translateAll(form);
        });
    });

    // ============================================================
    // STOP BUTTON
    // ============================================================

    stopButton.addEventListener("click", () => {
        if (!isRunning) return;

        stopRequested = true;
        stopButton.disabled = true;

        showStatus(
            message("stopped", "Stopping after the current batch..."),
            "warning"
        );
    });

})();