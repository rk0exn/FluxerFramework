export default
{
    iconLinks:
    [
        {
            icon: 'book',
            href: 'https://docs.fluxer.com/',
            title: 'Fluxer API'
        },
        {
            icon: 'github',
            href: 'https://github.com/discord-net/Discord.Net/tree/3.20.2',
            title: '基準ソース: Discord.NET 3.20.2'
        }
    ],
    start: () =>
    {
        // Ugly hack to improve toc filter.
        let target = document.getElementById("toc");

        if (!target) return;

        let config = { attributes: false, childList: true, subtree: true };
        let observer = new MutationObserver((list) =>
        {
            for (const mutation of list)
            {
                if (mutation.type === "childList" && mutation.target == target)
                {
                    let scrollValue = localStorage.getItem("tocScroll");

                    // Add event to store scroll pos.
                    let tocDiv = target.getElementsByClassName("flex-fill")[0];

                    tocDiv.addEventListener("scroll", (event) =>
                    {
                        if (event.target.scrollTop >= 0)
                        {
                            localStorage.setItem("tocScroll", event.target.scrollTop);
                        }
                    });

                    if (scrollValue && scrollValue >= 0)
                    {
                        tocDiv.scroll(0, scrollValue);
                    }

                    observer.disconnect();
                    break;
                }
            }
        });

        observer.observe(target, config);
    }
}
