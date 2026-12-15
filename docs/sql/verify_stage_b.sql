SELECT code, display_order FROM public.registration_status ORDER BY display_order;

SELECT e.id, e.current_participants AS stored, COALESCE(c.cnt, 0) AS expected
FROM public.event e
LEFT JOIN (
    SELECT er.event_id, COUNT(*) AS cnt
    FROM public.event_registration er
    JOIN public.registration_status rs ON rs.id = er.status_id
    WHERE rs.code IN ('Pending', 'Confirmed', 'Attended', 'NoShow')
    GROUP BY er.event_id
) c ON c.event_id = e.id
ORDER BY e.id;

SELECT pa.id, pa.photos_count, COALESCE(c.cnt, 0) AS expected
FROM public.photo_album pa
LEFT JOIN (
    SELECT album_id, COUNT(*) AS cnt
    FROM public.photo
    GROUP BY album_id
) c ON c.album_id = pa.id
ORDER BY pa.id;

SELECT COUNT(*) FILTER (WHERE is_approved = false) AS not_approved,
       COUNT(*) FILTER (WHERE consent_to_pd_processing = false) AS no_consent
FROM public.users;

SELECT r.code, p.page_key, COUNT(*) AS grants
FROM public.role_permission rp
JOIN public.role r ON r.id = rp.role_id
JOIN public.access_page p ON p.id = rp.access_page_id
WHERE p.page_key IN ('admin_events', 'admin_articles', 'admin_albums', 'notifications')
GROUP BY r.code, p.page_key
ORDER BY r.code, p.page_key;

SELECT COUNT(*) AS guest_admin_grants
FROM public.role_permission rp
JOIN public.role r ON r.id = rp.role_id
JOIN public.access_page p ON p.id = rp.access_page_id
WHERE r.code = 'Guest' AND p.page_key LIKE 'admin%';