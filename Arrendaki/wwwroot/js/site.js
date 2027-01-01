(() => {
    "use strict";

    document.documentElement.classList.add("js");

    const header = document.querySelector(".site-header");
    if (header) {
        const compactarCabecalho = () => header.classList.toggle("is-compact", window.scrollY > 24);
        compactarCabecalho();
        window.addEventListener("scroll", compactarCabecalho, { passive: true });
    }

    const sidebar = document.getElementById("adminSidebar");
    const menuToggle = document.getElementById("adminMenuToggle");
    const sidebarBackdrop = document.getElementById("adminSidebarBackdrop");
    if (sidebar && menuToggle && sidebarBackdrop) {
        const breakpoint = window.matchMedia("(max-width: 991.98px)");
        const atualizarEstado = () => {
            const mobile = breakpoint.matches;
            if (mobile) {
                document.body.classList.add("admin-sidebar-collapsed");
                document.body.classList.remove("admin-sidebar-open");
                menuToggle.setAttribute("aria-expanded", "false");
                menuToggle.setAttribute("aria-label", "Abrir menu administrativo");
            } else {
                document.body.classList.remove("admin-sidebar-open", "admin-sidebar-collapsed");
                menuToggle.setAttribute("aria-expanded", "true");
                menuToggle.setAttribute("aria-label", "Recolher menu administrativo");
            }
        };
        const fecharMenu = () => {
            document.body.classList.remove("admin-sidebar-open");
            document.body.classList.add("admin-sidebar-collapsed");
            menuToggle.setAttribute("aria-expanded", "false");
            menuToggle.setAttribute("aria-label", "Abrir menu administrativo");
        };

        atualizarEstado();
        menuToggle.addEventListener("click", () => {
            if (breakpoint.matches) {
                const aberto = document.body.classList.toggle("admin-sidebar-open");
                menuToggle.setAttribute("aria-expanded", String(aberto));
                menuToggle.setAttribute("aria-label", aberto ? "Fechar menu administrativo" : "Abrir menu administrativo");
            } else {
                const recolhido = document.body.classList.toggle("admin-sidebar-collapsed");
                menuToggle.setAttribute("aria-expanded", String(!recolhido));
                menuToggle.setAttribute("aria-label", recolhido ? "Expandir menu administrativo" : "Recolher menu administrativo");
            }
        });
        sidebarBackdrop.addEventListener("click", fecharMenu);
        sidebar.querySelectorAll("a").forEach(link => link.addEventListener("click", () => {
            if (breakpoint.matches) fecharMenu();
        }));
        document.addEventListener("keydown", event => {
            if (event.key === "Escape" && document.body.classList.contains("admin-sidebar-open")) {
                fecharMenu();
                menuToggle.focus();
            }
        });
        breakpoint.addEventListener?.("change", atualizarEstado);
        window.addEventListener("resize", atualizarEstado);
    }

    const anuncioElements = document.querySelectorAll(".anuncio");
    if ("IntersectionObserver" in window && !window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        const observer = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (!entry.isIntersecting) return;
                entry.target.classList.add("anuncio-visivel");
                observer.unobserve(entry.target);
            });
        }, { threshold: 0.08 });

        anuncioElements.forEach(anuncio => {
            anuncio.classList.add("anuncio-revelar");
            observer.observe(anuncio);
        });
    }

    document.querySelectorAll(".property-gallery").forEach(gallery => {
        const links = Array.from(gallery.querySelectorAll("[data-gallery-image]"));
        if (!links.length) return;

        const dialog = document.createElement("dialog");
        dialog.className = "property-gallery-dialog";
        dialog.setAttribute("aria-label", "Galeria de fotografias do imóvel");

        const closeButton = document.createElement("button");
        closeButton.type = "button";
        closeButton.className = "gallery-dialog-close";
        closeButton.textContent = "Fechar";
        closeButton.setAttribute("aria-label", "Fechar galeria");

        const previousButton = document.createElement("button");
        previousButton.type = "button";
        previousButton.className = "gallery-dialog-previous";
        previousButton.textContent = "Anterior";
        previousButton.setAttribute("aria-label", "Fotografia anterior");

        const nextButton = document.createElement("button");
        nextButton.type = "button";
        nextButton.className = "gallery-dialog-next";
        nextButton.textContent = "Seguinte";
        nextButton.setAttribute("aria-label", "Fotografia seguinte");

        const image = document.createElement("img");
        const caption = document.createElement("p");
        caption.className = "gallery-dialog-caption";
        dialog.append(closeButton, previousButton, image, nextButton, caption);
        document.body.append(dialog);

        let currentIndex = 0;
        let activeLink = null;
        let pointerStart = null;

        const showImage = index => {
            currentIndex = (index + links.length) % links.length;
            const link = links[currentIndex];
            const thumbnail = link.querySelector("img");
            image.src = link.dataset.galleryImage;
            image.alt = thumbnail ? thumbnail.alt : "";
            caption.textContent = `${currentIndex + 1} / ${links.length}`;
            previousButton.hidden = links.length < 2;
            nextButton.hidden = links.length < 2;
        };

        links.forEach((link, index) => {
            link.addEventListener("click", event => {
                if (typeof dialog.showModal !== "function") return;
                event.preventDefault();
                activeLink = link;
                showImage(index);
                dialog.showModal();
                closeButton.focus();
            });
        });

        closeButton.addEventListener("click", () => dialog.close());
        previousButton.addEventListener("click", () => showImage(currentIndex - 1));
        nextButton.addEventListener("click", () => showImage(currentIndex + 1));
        dialog.addEventListener("click", event => {
            if (event.target === dialog) dialog.close();
        });
        dialog.addEventListener("keydown", event => {
            if (event.key === "ArrowLeft" && links.length > 1) {
                event.preventDefault();
                showImage(currentIndex - 1);
            } else if (event.key === "ArrowRight" && links.length > 1) {
                event.preventDefault();
                showImage(currentIndex + 1);
            }
        });
        dialog.addEventListener("close", () => {
            if (activeLink) activeLink.focus();
        });
        image.addEventListener("pointerdown", event => {
            if (event.pointerType === "touch") {
                pointerStart = { x: event.clientX, y: event.clientY };
            }
        });
        image.addEventListener("pointerup", event => {
            if (!pointerStart || links.length < 2) return;
            const horizontal = event.clientX - pointerStart.x;
            const vertical = event.clientY - pointerStart.y;
            pointerStart = null;
            if (Math.abs(horizontal) > 48 && Math.abs(horizontal) > Math.abs(vertical)) {
                showImage(currentIndex + (horizontal < 0 ? 1 : -1));
            }
        });
    });

    document.querySelectorAll("form[data-confirm]").forEach(form => {
        form.addEventListener("submit", event => {
            if (!window.confirm(form.dataset.confirm || "Confirma esta ação?")) {
                event.preventDefault();
            }
        });
    });

    document.querySelectorAll("form").forEach(form => {
        form.addEventListener("submit", event => {
            if (event.defaultPrevented) return;
            if (!form.checkValidity()) return;
            if (form.dataset.submitting === "true") {
                event.preventDefault();
                return;
            }
            form.dataset.submitting = "true";
            form.classList.add("form-submitting");
            form.setAttribute("aria-busy", "true");
            form.querySelectorAll("button[type=submit], input[type=submit]").forEach(button => {
                button.setAttribute("data-submit-button", "");
            });
        });
    });

    document.querySelectorAll(".alert-success[data-auto-dismiss]").forEach(alert => {
        window.setTimeout(() => {
            alert.classList.add("alert-dismissed");
            window.setTimeout(() => alert.remove(), 250);
        }, 6500);
    });

    const filterForm = document.querySelector("[data-live-filters]");
    const resultContainer = document.querySelector("[data-announcement-results]");
    const liveStatus = document.querySelector("[data-live-filter-status]");
    const resultCount = document.querySelector("[data-results-count]");
    const resultLabel = document.querySelector("[data-results-label]");

    if (filterForm && resultContainer && liveStatus && resultCount && resultLabel) {
        let requestId = 0;
        const createElement = (tag, className, text) => {
            const element = document.createElement(tag);
            if (className) element.className = className;
            if (text !== undefined) element.textContent = text;
            return element;
        };

        const mostrarVazio = () => {
            const empty = createElement("div", "anuncios-vazio");
            empty.setAttribute("role", "status");
            empty.append(
                createElement("h3", "", "Nenhum imóvel encontrado"),
                createElement("p", "", "Não há anúncios que correspondam aos filtros selecionados."),
            );
            const link = createElement("a", "btn btn-primary", "Ver todos os imóveis");
            link.href = "/Anuncios/Index";
            empty.append(link);
            resultContainer.replaceChildren(empty);
        };

        const renderResults = anuncios => {
            if (anuncios.length === 0) {
                mostrarVazio();
                return;
            }

            const row = createElement("div", "row g-4");
            anuncios.forEach(anuncio => {
                const column = createElement("div", "col-12 col-sm-6 col-lg-4");
                const card = createElement("article", "anuncio anuncio-revelar anuncio-visivel");
                const imageBox = createElement("div", "anuncio-imagem");
                if (anuncio.foto) {
                    const image = createElement("img");
                    image.src = `/uploads/${encodeURIComponent(anuncio.foto)}`;
                    image.alt = `Fotografia do imóvel: ${anuncio.titulo}`;
                    image.loading = "lazy";
                    imageBox.append(image);
                } else {
                    imageBox.append(createElement("div", "sem-foto", "Fotografia não disponível"));
                }
                imageBox.append(createElement("span", "anuncio-etiqueta", "Disponível"));

                const content = createElement("div", "anuncio-conteudo");
                content.append(createElement("p", "anuncio-local", `${anuncio.bairro}, ${anuncio.municipio}`));
                const heading = createElement("h3");
                const link = createElement("a", "anuncio-titulo stretched-link", anuncio.titulo);
                link.href = `/Anuncios/Detalhe/${encodeURIComponent(anuncio.id)}`;
                heading.append(link);
                content.append(heading);
                content.append(createElement("div", "anuncio-detalhes", anuncio.tipologia));
                const price = createElement("div", "anuncio-preco",
                    `${new Intl.NumberFormat("pt-PT").format(Number(anuncio.precoMensal))} Kz`);
                price.append(createElement("span", "", " / mês"));
                content.append(price);
                card.append(imageBox, content);
                column.append(card);
                row.append(column);
            });
            resultContainer.replaceChildren(row);
        };

        const atualizarResultados = async () => {
            const thisRequest = ++requestId;
            const url = new URL(filterForm.dataset.filterUrl, window.location.origin);
            new FormData(filterForm).forEach((value, key) => {
                if (typeof value === "string" && value.trim()) url.searchParams.set(key, value);
            });
            liveStatus.textContent = "A atualizar anúncios…";
            liveStatus.classList.remove("filter-error");
            filterForm.setAttribute("aria-busy", "true");
            try {
                const response = await fetch(url, { headers: { "Accept": "application/json" } });
                if (!response.ok) throw new Error(`Pedido de filtros falhou (${response.status}).`);
                const anuncios = await response.json();
                if (thisRequest !== requestId) return;
                renderResults(anuncios);
                resultCount.textContent = String(anuncios.length);
                resultLabel.textContent = anuncios.length === 1 ? "imóvel" : "imóveis";
                liveStatus.textContent = `${anuncios.length} ${anuncios.length === 1 ? "imóvel encontrado" : "imóveis encontrados"}.`;
                const pageParams = new URLSearchParams(url.searchParams);
                pageParams.delete("handler");
                const query = pageParams.toString();
                window.history.replaceState(null, "", `${window.location.pathname}${query ? `?${query}` : ""}`);
            } catch {
                if (thisRequest === requestId) {
                    liveStatus.textContent = "Não foi possível atualizar os anúncios. Pode submeter a pesquisa para tentar novamente.";
                    liveStatus.classList.remove("visually-hidden");
                    liveStatus.classList.add("filter-error");
                }
            } finally {
                if (thisRequest === requestId) {
                    filterForm.removeAttribute("aria-busy");
                    liveStatus.classList.remove("visually-hidden");
                }
            }
        };

        let debounce;
        filterForm.addEventListener("change", () => {
            window.clearTimeout(debounce);
            debounce = window.setTimeout(atualizarResultados, 180);
        });
        filterForm.addEventListener("submit", event => {
            event.preventDefault();
            atualizarResultados();
        });
    }

    const galleryLinks = [...document.querySelectorAll("[data-gallery-image]")];
    if (galleryLinks.length) {
        const viewer = createElement("div", "gallery-viewer");
        viewer.hidden = true;
        viewer.setAttribute("role", "dialog");
        viewer.setAttribute("aria-modal", "true");
        viewer.setAttribute("aria-label", "Galeria de fotografias do imóvel");
        const close = createElement("button", "", "Fechar");
        close.type = "button";
        const image = createElement("img");
        image.alt = "";
        image.draggable = false;
        const caption = createElement("p", "gallery-caption");
        const controls = createElement("div", "gallery-viewer-controls");
        const previous = createElement("button", "", "Anterior");
        const next = createElement("button", "", "Seguinte");
        previous.type = "button";
        next.type = "button";
        controls.append(previous, next);
        viewer.append(close, image, caption, controls);
        document.body.append(viewer);

        let currentIndex = 0;
        let focusOrigin = null;
        const displayImage = index => {
            currentIndex = (index + galleryLinks.length) % galleryLinks.length;
            const link = galleryLinks[currentIndex];
            image.src = link.href;
            image.alt = link.dataset.galleryAlt || "Fotografia do imóvel";
            caption.textContent = `${currentIndex + 1} de ${galleryLinks.length}`;
            previous.hidden = galleryLinks.length < 2;
            next.hidden = galleryLinks.length < 2;
        };
        const closeViewer = () => {
            viewer.hidden = true;
            document.body.classList.remove("viewer-open");
            focusOrigin?.focus();
        };
        galleryLinks.forEach((link, index) => link.addEventListener("click", event => {
            event.preventDefault();
            focusOrigin = link;
            displayImage(index);
            viewer.hidden = false;
            document.body.classList.add("viewer-open");
            close.focus();
        }));
        close.addEventListener("click", closeViewer);
        previous.addEventListener("click", () => displayImage(currentIndex - 1));
        next.addEventListener("click", () => displayImage(currentIndex + 1));
        viewer.addEventListener("click", event => {
            if (event.target === viewer) closeViewer();
        });
        document.addEventListener("keydown", event => {
            if (viewer.hidden) return;
            if (event.key === "Escape") closeViewer();
            if (event.key === "ArrowLeft") displayImage(currentIndex - 1);
            if (event.key === "ArrowRight") displayImage(currentIndex + 1);
            if (event.key === "Tab") {
                const focusable = [...viewer.querySelectorAll("button:not([hidden])")];
                const first = focusable[0];
                const last = focusable[focusable.length - 1];
                if (event.shiftKey && document.activeElement === first) {
                    event.preventDefault();
                    last.focus();
                } else if (!event.shiftKey && document.activeElement === last) {
                    event.preventDefault();
                    first.focus();
                }
            }
        });
        let touchStartX = 0;
        viewer.addEventListener("touchstart", event => {
            touchStartX = event.changedTouches[0].clientX;
        }, { passive: true });
        viewer.addEventListener("touchend", event => {
            const difference = event.changedTouches[0].clientX - touchStartX;
            if (Math.abs(difference) < 55 || galleryLinks.length < 2) return;
            displayImage(currentIndex + (difference < 0 ? 1 : -1));
        }, { passive: true });
    }
})();
